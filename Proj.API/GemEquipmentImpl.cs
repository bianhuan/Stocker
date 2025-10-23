using Microsoft.Extensions.Options;
using Proj.API.Helpers;
using Proj.API.Services;
using Proj.CacheData;
using Proj.HostComm;
using Proj.Log;
using Secs4Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Proj.API
{
    public class GemEquipmentImpl : IGemEquipment, IDisposable
    {
        private readonly BindingList<Secs4Net.PrimaryMessageWrapper> recvBuffer = new();
        private CancellationTokenSource _cancellationTokenSource = new();
        private readonly Secs4Net.ISecsGemLogger _logger;
        private readonly ISecsGemConfigService _configService;
        private readonly ISecsConnectionFactory _connectionFactory;

        public SecsGem SecsGem { get; set; }
        public IOptions<SecsGemOptions> Option { get; set; }
        private bool _disposed = false;

        public string MDLN { get; set; } = "AMHS";
        private bool _IsConnected = false;
        /// <summary>
        /// 软件版本号 - 只读属性，自动获取程序集版本号
        /// </summary>
        public string SoftRev
        {
            get
            {
                try
                {
                    var assembly = Assembly.GetExecutingAssembly();
                    var version = assembly.GetName().Version;
                    return version != null ? $"V{version.Major}.{version.Minor}.{version.Build}" : "V1.0.0";
                }
                catch
                {
                    return "V1.0.0";
                }
            }
        }
        public int CommunicationState { get; set; }
        public int ControlState { get; set; } = (int)Proj.API.ControlState.Unknown;
        public bool IsOnline { get; private set; }
        public bool IsLocal { get; private set; } = true;
        public SecsMessage? PrimaryMessage { get; set; }

        public event EventHandler<ConnectionState>? ConnectionChanged;
        public event EventHandler<uint>? EventPosted;
        public event EventHandler<uint>? AlarmPosted;
        public event EventHandler<SecsMessage>? MessageReceived;
        public event EventHandler<SecsMessage>? MessageSent;

        /// <summary>
        /// 内部方法：触发消息接收事件
        /// </summary>
        internal void OnMessageReceived(SecsMessage message)
        {
            try
            {
                MessageReceived?.Invoke(this, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GemEquipmentImpl] MessageReceived 事件触发失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 内部方法：触发消息发送事件
        /// </summary>
        internal void OnMessageSent(SecsMessage message)
        {
            try
            {
                MessageSent?.Invoke(this, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GemEquipmentImpl] MessageSent 事件触发失败: {ex.Message}");
            }
        }
        public event EventHandler<uint>? AlarmCleared;

        // 数据存储
        private readonly Dictionary<uint, DVItem> _dataVariables = new();
        private readonly Dictionary<uint, SVItem> _statusVariables = new();
        private readonly Dictionary<uint, ECItem> _equipmentConstants = new();
        private readonly Dictionary<uint, EventItem> _events = new();
        private readonly Dictionary<uint, AlarmItem> _alarms = new();
        private readonly Dictionary<uint, uint> _eventReportLinks = new();    //ceid和rptid的绑定
        private readonly Dictionary<uint, List<uint>> _reportVariables = new();
        private readonly HashSet<uint> _activeAlarms = new();

        /// <summary>
        /// 依赖注入构造函数 (推荐使用)
        /// </summary>
        /// <param name="configService">配置服务</param>
        /// <param name="connectionFactory">连接工厂</param>
        /// <param name="logger">日志记录器</param>
        public GemEquipmentImpl(
            ISecsGemConfigService configService,
            ISecsConnectionFactory connectionFactory,
            Secs4Net.ISecsGemLogger logger)
        {
            _configService = configService ?? throw new ArgumentNullException(nameof(configService));
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));

            // 如果传入的不是 GemSecsLogger，则包装它
            if (logger is GemSecsLogger)
            {
                _logger = logger;
            }
            else
            {
                _logger = new GemSecsLoggerWrapper(this, logger);
            }

            InitializeFromConfig();
        }

        /// <summary>
        /// 无参构造函数 - 从配置文件加载参数 (兼容性保留)
        /// </summary>
        public GemEquipmentImpl()
        {
            // 创建默认依赖
            _configService = new SecsGemConfigService();
            _connectionFactory = new SecsConnectionFactory();
            _logger = new GemSecsLogger(this);

            InitializeFromConfig();
        }

        /// <summary>
        /// 从配置初始化设备
        /// </summary>
        private void InitializeFromConfig()
        {
            ControlState = (int)Proj.API.ControlState.OfflineEquipment;
            CommunicationState = 0;

            // 从配置服务加载配置
            var config = _configService.LoadConfig();

            var options = Options.Create(new SecsGemOptions
            {
                IsActive = config.IsActive,
                IpAddress = config.IpAddress,
                Port = config.Port,
                SocketReceiveBufferSize = config.SocketReceiveBufferSize,
                DeviceId = config.DeviceId,
                // 设置超时时间 (单位: 毫秒)
                T3 = config.T3,  // Reply Timeout - 回复超时时间
                T5 = config.T5,  // Connect Separation Time - 连接分离时间
                T6 = config.T6,  // Control Transaction Timeout - 控制事务超时
                T7 = config.T7,  // Not Selected Timeout - 未选择超时
                T8 = config.T8,  // Network Intercharacter Timeout - 网络字符间超时
            });

            Option = options;
            Connection = _connectionFactory.CreateHsmsConnection(Option, _logger);
            SecsGem = _connectionFactory.CreateSecsGem(Option, Connection, _logger);

            // 订阅连接状态变化事件
            Connection.ConnectionChanged += OnConnectionStateChanged;

            Console.WriteLine($"[GemEquipmentImpl] 初始化完成 - IsActive: {config.IsActive}, IP: {config.IpAddress}:{config.Port}, DeviceId: {config.DeviceId}");
        }



        /// <summary>
        /// 有参构造函数 - 直接传入参数
        /// </summary>
        public GemEquipmentImpl(bool isactive, string ip, int port, int socketReceiveBufferSize, ushort deviceId)
        {
            ControlState = (int)Proj.API.ControlState.OfflineEquipment;
            CommunicationState = 0;

            // 创建默认依赖
            _configService = new SecsGemConfigService();
            _connectionFactory = new SecsConnectionFactory();
            _logger = new GemSecsLogger(this);

            var options = Options.Create(new SecsGemOptions
            {
                IsActive = isactive,
                IpAddress = ip,
                Port = port,
                SocketReceiveBufferSize = socketReceiveBufferSize,
                DeviceId = deviceId,
                // 设置超时时间 (单位: 毫秒)
                T3 = 45000,    // Reply Timeout - 回复超时时间 (45秒)
                T5 = 10000,    // Connect Separation Time - 连接分离时间 (10秒)
                T6 = 5000,     // Control Transaction Timeout - 控制事务超时 (5秒)
                T7 = 10000,    // Not Selected Timeout - 未选择超时 (10秒)
                T8 = 5000      // Network Intercharacter Timeout - 网络字符间超时 (5秒)
            });
            Option = options;
            Connection = new HsmsConnection(Option, _logger);
            SecsGem = new SecsGem(Option, Connection, _logger);
            // 订阅连接状态变化事件
            Connection.ConnectionChanged += OnConnectionStateChanged;
        }

        public async Task ConnectAsync()
        {
            try
            {
                if (Connection?.State == ConnectionState.Selected)
                {
                    return;
                }

                Connection.Start(_cancellationTokenSource.Token);

                // 启动消息处理循环
                _ = Task.Run(async () => await ProcessMessagesAsync());

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void OnConnectionStateChanged(object? sender, ConnectionState state)
        {
            CommunicationState = (int)state;
            IsOnline = state == ConnectionState.Selected;
            _IsConnected = state == ConnectionState.Selected;
            ConnectionChanged?.Invoke(this, state);
            Console.WriteLine($"Connection state changed to: {state}");
            if (state == ConnectionState.Selected)
            {
                if (IsLocal)
                    GlobalData.Instance.gbControlState = DataTypeDef.ControlState.OnlineLocal;
                else
                    GlobalData.Instance.gbControlState = DataTypeDef.ControlState.OnlineRemote;
                GlobalData.Instance.gbHSMSState = DataTypeDef.HSMSState.Connected;
            }
            else
            {
                GlobalData.Instance.gbControlState = DataTypeDef.ControlState.EqOffline;
                GlobalData.Instance.gbHSMSState = DataTypeDef.HSMSState.NotConnected;
            }
        }

        /// <summary>
        /// 处理消息的主循环 - 基于 Secs4Net 标准模式
        /// </summary>
        private async Task ProcessMessagesAsync()
        {
            try
            {
                await foreach (var primaryMessage in SecsGem.GetPrimaryMessageAsync(_cancellationTokenSource.Token))
                {
                    if (_cancellationTokenSource.Token.IsCancellationRequested)
                        break;

                    recvBuffer.Add(primaryMessage);

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            var response = await ProcessPrimaryMessageAsync(primaryMessage.PrimaryMessage);
                            if (response != null)
                            {
                                await primaryMessage.TryReplyAsync(response);
                            }
                        }
                        catch (Exception ex)
                        {
                            // 记录错误但不中断处理
                        }
                    });
                }
            }
            catch (OperationCanceledException)
            {
                // 正常取消
            }
            catch (Exception ex)
            {
                // 记录错误
            }
        }

        public void Disconnect()
        {
            try
            {
                Console.WriteLine("[DEBUG] 开始断开连接...");

                // 取消当前的操作
                _cancellationTokenSource?.Cancel();

                // 强制停止连接
                if (Connection != null)
                {
                    Console.WriteLine($"[DEBUG] 当前连接状态: {Connection.State}");

                    // 强制断开连接
                    try
                    {
                        Connection.DisposeAsync().AsTask().Wait(TimeSpan.FromSeconds(3));
                        Console.WriteLine("[DEBUG] Connection 已强制断开");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[DEBUG] 强制断开连接时出错: {ex.Message}");
                    }
                    finally
                    {
                        // 清空连接对象
                        Connection = null!;
                        Console.WriteLine("[DEBUG] Connection 对象已清空");
                    }
                }

                // 更新状态
                IsOnline = false;
                CommunicationState = 0;
                ControlState = (int)Proj.API.ControlState.OfflineEquipment;

                // 连接已断开

                Console.WriteLine("[DEBUG] GEM Equipment disconnected successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error disconnecting equipment: {ex.Message}");
                throw;
            }
        }



        /// <summary>
        /// 模拟消息接收处理
        /// </summary>
        public async Task SimulateMessageReceived(SecsMessage message)
        {
            await Task.CompletedTask;
            Console.WriteLine($"Simulating received message S{message.S}F{message.F}");
            PrimaryMessage = message;

            // 处理消息并生成回复
            var response = await ProcessPrimaryMessageAsync(message);

            if (response != null)
            {
                Console.WriteLine($"Generated response S{response.S}F{response.F}");
            }
        }



        private async Task<SecsMessage?> ProcessPrimaryMessageAsync(SecsMessage message)
        {
            try
            {
                _logger?.Info($"处理消息: S{message.S}F{message.F}");

                return (message.S, message.F) switch
                {
                    // S1F1 - Are You There Request
                    (1, 1) => new SecsMessage(1, 2)
                    {
                        SecsItem = Item.L(
                            Item.U1(0), // COMMACK - Accept
                            Item.L(
                                Item.A(MDLN ?? ""),
                                Item.A(SoftRev ?? "")
                            )
                        )
                    },

                    // S1F3 - Selected Equipment Status Request
                    (1, 3) => await ProcessS1F3Async(message),

                    // S1F13 - Establish Communications Request
                    (1, 13) => new SecsMessage(1, 14)
                    {
                        SecsItem = Item.L(
                            Item.B(0X00), // COMMACK - Accept
                            Item.L(
                                Item.A(MDLN ?? ""),
                                Item.A(SoftRev ?? "")
                            )
                        )
                    },

                    // S1F15 - Request OFF-LINE
                    (1, 15) => await ProcessS1F15Async(message),

                    // S1F17 - Request ON-LINE
                    (1, 17) => await ProcessS1F17Async(message),

                    // S2F17 - Date and Time Request
                    (2, 17) => new SecsMessage(2, 18)
                    {
                        SecsItem = Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                    },

                    // S2F15 - Specified Equipment Const Request
                    (2, 15) => await ProcessS2F15Async(message),

                    // S2F31 - Date and Time Set Request
                    (2, 31) => await ProcessS2F31Async(message),

                    // S2F33 - Define Report
                    (2, 33) => await ProcessS2F33Async(message),

                    // S2F35 - Link Event Report
                    (2, 35) => await ProcessS2F35Async(message),

                    // S2F37 - Enable/Disable Event Report
                    (2, 37) => await ProcessS2F37Async(message),

                    // S2F41 - remote command :Abort/Cancel/Install/Pause/Remove/Resume/Retry
                    (2, 41) => await ProcessS2F41Async(message),

                    // S2F49 - enhanced remote command :transfer
                    (2, 49) => await ProcessS2F49Async(message),

                    // S6F15 - Event Report Request
                    (6, 15) => await ProcessS6F15Async(message),

                    // S6F19 - Individual Report Request
                    (6, 19) => await ProcessS6F19Async(message),

                    //(2, 41) =>await OnHostCommandAsync(message),
                    _ => await ProcessUnknownMessageAsync(message)
                };
            }
            catch (Exception ex)
            {
                _logger?.Error($"处理消息失败: S{message.S}F{message.F}, {ex.Message}", message, ex);
                return null;
            }
        }

        public async Task<SecsMessage> SendAsync(SecsMessage message, CancellationToken cancellationToken = default)
        {
            // 检查连接状态是否为 Selected
            if (Connection?.State != ConnectionState.Selected)
            {
                throw new InvalidOperationException($"Equipment not in Selected state. Current state: {Connection?.State}. Please wait for connection to be established.");
            }

            Console.WriteLine($"[SEND] S{message.S}F{message.F} - 开始发送...");

            try
            {
                // 使用自定义超时时间
                using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                using var combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

                var reply = await SecsGem.SendAsync(message, combinedCts.Token);

                // 触发消息发送事件
                MessageSent?.Invoke(this, message);

                Console.WriteLine($"[SUCCESS] S{message.S}F{message.F} → S{reply.S}F{reply.F}");
                return reply;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine($"[CANCELLED] S{message.S}F{message.F} - 操作被取消");
                throw;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"[TIMEOUT] S{message.S}F{message.F} - T3 超时 (10秒内未收到回复)");
                throw new TimeoutException($"S{message.S}F{message.F} 消息超时：10秒内未收到回复");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] S{message.S}F{message.F} - {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 生成模拟的回复消息
        /// </summary>
        private async Task<SecsMessage> GenerateSimulatedResponse(SecsMessage primaryMessage)
        {
            await Task.CompletedTask;

            return (primaryMessage.S, primaryMessage.F) switch
            {
                // S1F1 -> S1F2
                (1, 1) => new SecsMessage(1, 2) { SecsItem = Item.L() },

                // S1F13 -> S1F14
                (1, 13) => new SecsMessage(1, 14)
                {
                    SecsItem = Item.L(
                        Item.U1(0), // COMMACK - Accept
                        Item.L(
                            Item.A(MDLN ?? ""),
                            Item.A(SoftRev ?? "")
                        )
                    )
                },

                // S2F17 -> S2F18
                (2, 17) => new SecsMessage(2, 18)
                {
                    SecsItem = Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                },

                // S1F3 -> S1F4
                (1, 3) => new SecsMessage(1, 4)
                {
                    SecsItem = Item.L(
                        Item.U1((byte)CommunicationState),
                        Item.U1((byte)ControlState)
                    )
                },

                // 默认回复
                _ => new SecsMessage((byte)primaryMessage.S, (byte)(primaryMessage.F + 1))
                {
                    SecsItem = Item.L()
                }
            };
        }




        public HsmsConnection Connection { get; set; } = null!; // 简化实现

        public bool IsConnected => _IsConnected;

        // 添加缺失的方法
        public void SendMessage(int stream, int function, Item secsItem, bool replyExpected = true)
        {
            if (SecsGem == null)
                throw new InvalidOperationException("SecsGem not initialized. Call Connect() first.");

            Console.WriteLine($"Sending message S{stream}F{function}");
            var message = new SecsMessage((byte)stream, (byte)function) { SecsItem = secsItem };

            _ = Task.Run(async () =>
            {
                try
                {
                    if (replyExpected)
                    {
                        var response = await SecsGem.SendAsync(message);

                        // 触发消息发送事件
                        MessageSent?.Invoke(this, message);

                        Console.WriteLine($"Received response S{response.S}F{response.F}");
                    }
                    else
                    {
                        await SecsGem.SendAsync(message);

                        // 触发消息发送事件
                        MessageSent?.Invoke(this, message);

                        Console.WriteLine($"Message S{stream}F{function} sent successfully");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending message S{stream}F{function}: {ex.Message}");
                }
            });
        }

        public void ReplyMessage(SecsMessage primaryMessage, SecsMessage replyMessage)
        {
            if (!IsOnline)
            {
                Console.WriteLine("Warning: Equipment not connected, cannot send reply");
                return;
            }

            try
            {
                // 模拟回复发送
                Console.WriteLine($"Reply sent: S{replyMessage.S}F{replyMessage.F} to S{primaryMessage.S}F{primaryMessage.F}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending reply: {ex.Message}");
            }
        }

        public ConnectionState GetConnectionState() => (ConnectionState)CommunicationState;
        public ControlState GetControlState() => (ControlState)ControlState;



        #region 简化的接口实现

        public virtual async Task<bool> OnCommEstablishedAsync() { await Task.CompletedTask; return true; }
        public virtual async Task OnCommDisabledAsync() { await Task.CompletedTask; }
        public virtual async Task<bool> OnHostRequestOnlineAsync() { await Task.CompletedTask; return true; }
        public virtual async Task OnSwitchOfflineAsync() { await Task.CompletedTask; }
        public virtual async Task OnSwitchOnlineAsync() { await Task.CompletedTask; }
        public virtual async Task OnSwitchLocalAsync() { await Task.CompletedTask; }
        public virtual async Task OnSwitchRemoteAsync() { await Task.CompletedTask; }
        public virtual async Task<Item> OnGetDVAsync(uint dvid)
        {
            await Task.CompletedTask;
            try
            {
                if (_dataVariables.TryGetValue(dvid, out var dv))
                {
                    // 根据数据类型转换为相应的SECS Item
                    return ConvertValueToSecsItem(dv.Value);
                }
                else
                {
                    _logger?.Warning($"请求的数据变量不存在: DVID={dvid}");
                    return Item.L(); // 返回空列表表示无效
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"获取数据变量失败: DVID={dvid}, {ex.Message}", null, ex);
                return Item.L();
            }
        }

        public virtual async Task<Item> OnGetSVAsync(uint svid)
        {
            await Task.CompletedTask;
            try
            {
                if (_statusVariables.TryGetValue(svid, out var sv))
                {
                    return ConvertValueToSecsItem(sv.Value);
                }
                else
                {
                    _logger?.Warning($"请求的状态变量不存在: SVID={svid}");
                    return Item.L();
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"获取状态变量失败: SVID={svid}, {ex.Message}", null, ex);
                return Item.L();
            }
        }

        public virtual async Task<Item> OnGetECAsync(uint ecid)
        {
            await Task.CompletedTask;
            try
            {
                if (_equipmentConstants.TryGetValue(ecid, out var ec))
                {
                    return ConvertValueToSecsItem(ec.Value);
                }
                else
                {
                    _logger?.Warning($"请求的设备常数不存在: ECID={ecid}");
                    return Item.L();
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"获取设备常数失败: ECID={ecid}, {ex.Message}", null, ex);
                return Item.L();
            }
        }

        public virtual async Task<bool> OnSetECAsync(uint ecid, Item value)
        {
            await Task.CompletedTask;
            try
            {
                if (_equipmentConstants.TryGetValue(ecid, out var ec))
                {
                    var newValue = ConvertSecsItemToValue(value);

                    // 验证值范围（如果定义了）
                    if (IsValueInRange(newValue, ec.MinValue, ec.MaxValue))
                    {
                        ec.Value = newValue;
                        _logger?.Info($"设备常数已更新: ECID={ecid}, 新值={newValue}");
                        return true;
                    }
                    else
                    {
                        _logger?.Warning($"设备常数值超出范围: ECID={ecid}, 值={newValue}, 范围=[{ec.MinValue}, {ec.MaxValue}]");
                        return false;
                    }
                }
                else
                {
                    _logger?.Warning($"要设置的设备常数不存在: ECID={ecid}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"设置设备常数失败: ECID={ecid}, {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> UpdateSVAsync(uint svid, object value)
        {
            await Task.CompletedTask;
            try
            {
                if (_statusVariables.TryGetValue(svid, out var sv))
                {
                    var oldValue = sv.Value;
                    sv.Value = value;
                    _logger?.Info($"状态变量已更新: SVID={svid}, 原值={oldValue}, 新值={value}");

                    // 发送状态变量变化事件 (可选)
                    await PostEventAsync(500, Item.L(
                        Item.U4(svid),
                        ConvertValueToSecsItem(oldValue),
                        ConvertValueToSecsItem(value)
                    ));

                    return true;
                }
                else
                {
                    _logger?.Warning($"要更新的状态变量不存在: SVID={svid}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"更新状态变量失败: SVID={svid}, {ex.Message}", null, ex);
                return false;
            }
        }
        public virtual bool OnConnect() { return true; }
        public virtual void OnDisconnect() { }
        #endregion



        /// <summary>
        /// 将C#值转换为SECS Item
        /// </summary>
        private Item ConvertValueToSecsItem(object value)
        {
            return value switch
            {
                string str => Item.A(str),
                bool b => Item.Boolean(b),
                byte b => Item.U1(b),
                ushort us => Item.U2(us),
                uint ui => Item.U4(ui),
                ulong ul => Item.U8(ul),
                sbyte sb => Item.I1(sb),
                short s => Item.I2(s),
                int i => Item.I4(i),
                long l => Item.I8(l),
                float f => Item.F4(f),
                double d => Item.F8(d),
                DateTime dt => Item.A(dt.ToString("yyyyMMddHHmmss")),
                _ => Item.A(value?.ToString() ?? "")
            };
        }

        /// <summary>
        /// 将SECS Item转换为C#值
        /// </summary>
        private object ConvertSecsItemToValue(Item item)
        {
            try
            {
                return item.Format switch
                {
                    SecsFormat.ASCII => item.ToString(),
                    SecsFormat.Boolean => item.ToString() == "True",
                    SecsFormat.U1 => Convert.ToByte(item.ToString()),
                    SecsFormat.U2 => Convert.ToUInt16(item.ToString()),
                    SecsFormat.U4 => Convert.ToUInt32(item.ToString()),
                    SecsFormat.U8 => Convert.ToUInt64(item.ToString()),
                    SecsFormat.I1 => Convert.ToSByte(item.ToString()),
                    SecsFormat.I2 => Convert.ToInt16(item.ToString()),
                    SecsFormat.I4 => Convert.ToInt32(item.ToString()),
                    SecsFormat.I8 => Convert.ToInt64(item.ToString()),
                    SecsFormat.F4 => Convert.ToSingle(item.ToString()),
                    SecsFormat.F8 => Convert.ToDouble(item.ToString()),
                    _ => item.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger?.Warning($"SECS Item转换失败: {ex.Message}, 使用字符串值");
                return item.ToString();
            }
        }

        /// <summary>
        /// 检查值是否在指定范围内
        /// </summary>
        private bool IsValueInRange(object value, object minValue, object maxValue)
        {
            try
            {
                if (value is IComparable comparable && minValue is IComparable min && maxValue is IComparable max)
                {
                    return comparable.CompareTo(min) >= 0 && comparable.CompareTo(max) <= 0;
                }
                return true; // 如果无法比较，则认为有效
            }
            catch
            {
                return true; // 比较失败时认为有效
            }
        }

        /// <summary>
        /// 获取变量值（支持DV和SV）
        /// </summary>
        private async Task<Item> GetVariableValueAsync(uint vid)
        {
            await Task.CompletedTask;

            // 先尝试从DV中获取
            if (_dataVariables.TryGetValue(vid, out var dv))
            {
                return ConvertValueToSecsItem(dv.Value);
            }

            // 再尝试从SV中获取
            if (_statusVariables.TryGetValue(vid, out var sv))
            {
                return ConvertValueToSecsItem(sv.Value);
            }

            // 如果都没找到，返回空值
            return Item.A("");
        }

        /// <summary>
        /// 发送S6F11事件报告
        /// </summary>
        private async Task SendEventReportAsync_old(uint eventId, Item reportData)
        {
            try
            {
                if (Connection == null || Connection.State != ConnectionState.Selected)
                {
                    _logger?.Warning($"连接未建立，无法发送事件报告。Connection: {Connection?.State}");
                    Console.WriteLine($"[DEBUG] 事件发送失败 - 连接状态: {Connection?.State}");
                    return;
                }

                var eventReport = Item.L(
                        Item.U4(0u),
                        Item.U4(eventId),                    // CEID - Collection Event ID
                        Item.L(reportData)         // Report Data
                );

                var message = new SecsMessage(6, 11, false) // S6F11 - Event Report Send
                {
                    SecsItem = eventReport
                };

                await SecsGem.SendAsync(message);

                // 触发消息发送事件
                MessageSent?.Invoke(this, message);

                _logger?.Info($"S6F11事件报告已发送: EventID={eventId}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送S6F11事件报告失败: EventID={eventId}, {ex.Message}", null, ex);
            }
        }
        private async Task SendEventReportAsync(uint eventId, Item reportData)
        {
            try
            {
                if (Connection == null || Connection.State != ConnectionState.Selected)
                {
                    _logger?.Warning($"连接未建立，无法发送事件报告。Connection: {Connection?.State}");
                    Console.WriteLine($"[DEBUG] 事件发送失败 - 连接状态: {Connection?.State}");
                    return;
                }

                var message = new SecsMessage(6, 11, false) // S6F11 - Event Report Send
                {
                    SecsItem = reportData   // 直接用 GenerateEventData 返回的结构
                };

                await SecsGem.SendAsync(message);

                try
                {
                    MessageSent?.Invoke(this, message);
                }
                catch (Exception ex)
                {
                    _logger?.Warning($"MessageSent 事件处理异常: {ex.Message}");
                }

                _logger?.Info($"S6F11 事件报告已发送: EventID={eventId}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送 S6F11 事件报告失败: EventID={eventId}, {ex.Message}", null, ex);
            }
        }


        /// <summary>
        /// 发送S5F1报警报告
        /// </summary>
        private async Task SendAlarmReportAsync(uint alarmId, bool isSet, string? alarmText = null, Item? alarmData = null)
        {
            try
            {
                if (Connection == null || Connection.State != ConnectionState.Selected)
                {
                    _logger?.Warning($"连接未建立，无法发送报警报告。Connection: {Connection?.State}");
                    Console.WriteLine($"[DEBUG] 报警发送失败 - 连接状态: {Connection?.State}");
                    return;
                }

                // 处理中文字符编码问题
                var alarmTextBytes = System.Text.Encoding.UTF8.GetBytes(alarmText ?? "");
                var alarmTextAscii = System.Text.Encoding.ASCII.GetString(
                    System.Text.Encoding.Convert(System.Text.Encoding.UTF8, System.Text.Encoding.ASCII, alarmTextBytes)
                        .Select(b => b == 63 ? (byte)32 : b).ToArray()); // 将无法转换的字符替换为空格

                var alarmItems = new List<Item>
                {
                    Item.U1((byte)(isSet ? 128 : 0)),    // ALCD - Alarm Code (128=Set, 0=Clear)
                    Item.U4(alarmId),                     // ALID - Alarm ID
                    Item.A(alarmTextAscii)                // ALTX - Alarm Text (ASCII only)
                };

                if (alarmData != null)
                {
                    alarmItems.Add(alarmData);
                }

                var message = new SecsMessage(5, 1, true) // S5F1 - Alarm Report Send
                {
                    SecsItem = Item.L(alarmItems.ToArray())
                };

                var response = await SecsGem.SendAsync(message);

                // 触发消息发送事件
                MessageSent?.Invoke(this, message);

                _logger?.Info($"S5F1报警报告已发送: AlarmID={alarmId}, IsSet={isSet}, Response=S{response.S}F{response.F}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送S5F1报警报告失败: AlarmID={alarmId}, {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 处理S1F3 - Selected Equipment Status Request
        /// </summary>
        private async Task<SecsMessage> ProcessS1F3Async(SecsMessage message)
        {
            await Task.CompletedTask;

            // 获取请求的状态变量ID列表
            var requestedSvids = new List<uint>();
            if (message.SecsItem != null && message.SecsItem.Format == SecsFormat.List)
            {
                for (int i = 0; i < message.SecsItem.Count; i++)
                {
                    var item = message.SecsItem[i];
                    if (item.Format == SecsFormat.U4)
                    {
                        requestedSvids.Add(Convert.ToUInt32(item.ToString()));
                    }
                }
            }

            // 构建响应数据
            var responseItems = new List<Item>();
            foreach (var svid in requestedSvids)
            {
                var value = await OnGetSVAsync(svid);
                responseItems.Add(value);
            }

            return new SecsMessage(1, 4)
            {
                SecsItem = Item.L(responseItems.ToArray())
            };
        }

        /// <summary>
        /// 处理S1F15 - Request OFF-LINE
        /// </summary>
        private async Task<SecsMessage> ProcessS1F15Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                await SwitchOfflineAsync();
                return new SecsMessage(1, 16) { SecsItem = Item.U1(0) }; // OFLACK - Acknowledge
            }
            catch
            {
                return new SecsMessage(1, 16) { SecsItem = Item.U1(1) }; // OFLACK - Denied
            }
        }

        /// <summary>
        /// 处理S1F17 - Request ON-LINE
        /// </summary>
        private async Task<SecsMessage> ProcessS1F17Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                await SwitchOnlineAsync();
                var _message = new SecsMessage(1, 1) { SecsItem = Item.L() };
                await SendAsync(_message);
                await PostEventAsync((uint)EqpEvent.SCPaused);
                await PostEventAsync((uint)EqpEvent.SCAutoInitialized);
                await PostEventAsync((uint)EqpEvent.ControlStatusRemote);

                return GlobalData.Instance.gbControlState == DataTypeDef.ControlState.OnlineRemote 
                    ? new SecsMessage(1, 18) { SecsItem = Item.B(((byte)ONLACK.AlreadyOnline)) }
                    : new SecsMessage(1, 18) { SecsItem = Item.B((byte)ONLACK.Accept)}; // ONLACK - Acknowledge
            }
            catch
            {
                return new SecsMessage(1, 18) { SecsItem = Item.B((byte)ONLACK.NotReady) }; // ONLACK - Denied
            }
        }

        /// <summary>
        /// 处理S2F15 - Request ON-LINE
        /// </summary>
        private async Task<SecsMessage> ProcessS2F15Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                byte eac = 0x00; // 默认接受

                if (message.SecsItem == null || message.SecsItem.Format != SecsFormat.List)
                {
                    eac = 0x01; // 数据格式错误
                    return new SecsMessage(2, 16) { SecsItem = Item.B(new byte[] { eac }) };
                }

                var root = message.SecsItem;

                // 本地函数：把 Item 转成合适的 object（单值）
                object ParseItemValue(Item it)
                {
                    switch (it.Format)
                    {
                        case SecsFormat.U1:
                            return it.FirstValueOrDefault<byte>();
                        case SecsFormat.U2:
                            return it.FirstValueOrDefault<ushort>();
                        case SecsFormat.U4:
                            return it.FirstValueOrDefault<uint>();
                        case SecsFormat.U8:
                            return it.FirstValueOrDefault<ulong>();
                        case SecsFormat.I1:
                            return it.FirstValueOrDefault<sbyte>();
                        case SecsFormat.I2:
                            return it.FirstValueOrDefault<short>();
                        case SecsFormat.I4:
                            return it.FirstValueOrDefault<int>();
                        case SecsFormat.I8:
                            return it.FirstValueOrDefault<long>();
                        case SecsFormat.F4:
                            return it.FirstValueOrDefault<float>();
                        case SecsFormat.F8:
                            return it.FirstValueOrDefault<double>();
                        case SecsFormat.ASCII:
                        case SecsFormat.JIS8:
                            return it.GetString();
                        case SecsFormat.Binary:
                            {
                                var mem = it.GetMemory<byte>();
                                return mem.ToArray();
                            }
                        case SecsFormat.Boolean:
                            // treat boolean as byte(0/1)
                            return it.FirstValueOrDefault<byte>() != 0;
                        default:
                            return null;
                    }
                }

                // 本地函数：尝试把任意 numeric-like object 转成 decimal 方便比较
                bool TryToDecimal(object? o, out decimal d)
                {
                    d = 0m;
                    if (o == null) return false;

                    try
                    {
                        switch (o)
                        {
                            case byte b: d = b; return true;
                            case sbyte sb: d = sb; return true;
                            case ushort us: d = us; return true;
                            case short s: d = s; return true;
                            case uint ui: d = ui; return true;
                            case int i: d = i; return true;
                            case ulong ul: d = Convert.ToDecimal(ul); return true;
                            case long l: d = l; return true;
                            case float f: d = Convert.ToDecimal(f); return true;
                            case double db: d = Convert.ToDecimal(db); return true;
                            case decimal dec: d = dec; return true;
                            case string str when decimal.TryParse(str, out var dv): d = dv; return true;
                            case bool bv: d = bv ? 1m : 0m; return true;
                            default:
                                if (o is IConvertible)
                                {
                                    d = Convert.ToDecimal(o);
                                    return true;
                                }
                                return false;
                        }
                    }
                    catch
                    {
                        return false;
                    }
                }

                // 遍历每个 <L[2]> 对
                foreach (var pair in root.Items)
                {
                    if (pair == null || pair.Format != SecsFormat.List || pair.Items.Length < 2)
                    {
                        eac = 0x01; // 数据格式错误
                        break;
                    }

                    var ecidItem = pair.Items[0];
                    var ecvItem = pair.Items[1];

                    // 解析 ECID（支持 U1/U2/U4）
                    uint ecid;
                    switch (ecidItem.Format)
                    {
                        case SecsFormat.U1:
                            ecid = ecidItem.FirstValueOrDefault<byte>();
                            break;
                        case SecsFormat.U2:
                            ecid = ecidItem.FirstValueOrDefault<ushort>();
                            break;
                        case SecsFormat.U4:
                            ecid = ecidItem.FirstValueOrDefault<uint>();
                            break;
                        default:
                            eac = 0x01; // 不支持的 ECID 格式
                            ecid = 0;
                            break;
                    }

                    if (eac != 0x00) break;

                    // 查找 ECItem
                    if (!_equipmentConstants.TryGetValue(ecid, out var ec))
                    {
                        eac = 0x02; // Invalid ECID
                        break;
                    }

                    // 解析 ECV 值为 object
                    var newValue = ParseItemValue(ecvItem);
                    if (newValue == null)
                    {
                        eac = 0x01; // 格式/类型错误
                        break;
                    }

                    // 如果有 Min/Max 并且可比较，则做数值范围校验（尝试转换为 decimal）
                    bool hasRange = ec.MinValue is IConvertible && ec.MaxValue is IConvertible;
                    if (hasRange)
                    {
                        if (TryToDecimal(newValue, out var dv) &&
                            TryToDecimal(ec.MinValue, out var minv) &&
                            TryToDecimal(ec.MaxValue, out var maxv))
                        {
                            if (dv < minv || dv > maxv)
                            {
                                eac = 0x03; // Invalid ECV (out of range)
                                break;
                            }
                        }
                        else
                        {
                            // 如果任一无法转换为数值，则跳过范围校验或视为错误（这里选择视为错误）
                            eac = 0x01;
                            break;
                        }
                    }

                    // 更新值
                    ec.Value = newValue;
                    Console.WriteLine($"[S2F15] 更新 ECID={ecid}, 新值={newValue}");
                }

                return new SecsMessage(2, 16)
                {
                    SecsItem = Item.B(new byte[] { eac })
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[S2F15] 处理异常: {ex.Message}");
                return new SecsMessage(2, 16) { SecsItem = Item.B(new byte[] { 0x01 }) };
            }
        }



        /// <summary>
        /// 处理S2F31 - Date and Time Set Request     -------by lrh
        /// </summary>
        private async Task<SecsMessage> ProcessS2F31Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                // 解析 S2F31 的 SecsItem 结构为：<A 'yyyyMMddHHmmssff'>
                if (message.SecsItem == null || message.SecsItem.Format != SecsFormat.ASCII)
                {
                    return new SecsMessage(2, 32) { SecsItem = Item.U1(1) };
                }

                string timeString = message.SecsItem.GetString();

                // 校验长度
                if (string.IsNullOrWhiteSpace(timeString) || timeString.Length != 16)
                {
                    return new SecsMessage(2, 32) { SecsItem = Item.U1(1) };
                }

                try
                {
                    int year = int.Parse(timeString.Substring(0, 4));
                    int month = int.Parse(timeString.Substring(4, 2));
                    int day = int.Parse(timeString.Substring(6, 2));
                    int hour = int.Parse(timeString.Substring(8, 2));
                    int minute = int.Parse(timeString.Substring(10, 2));
                    int second = int.Parse(timeString.Substring(12, 2));
                    int centis = int.Parse(timeString.Substring(14, 2)); // 百分秒

                    // 这里可以调用系统 API 或写入日志，真正同步系统时钟
                    DateTime newTime = new DateTime(year, month, day, hour, minute, second, centis * 10);

                    Console.WriteLine($"[S2F31] 请求同步时间 -> {newTime:yyyy-MM-dd HH:mm:ss.fff}");

                    bool ok = SystemTimeHelper.SetTime(newTime);

                    return new SecsMessage(2, 32) { SecsItem = Item.B(ok ? (byte)0 : (byte)1) };


                    // 返回 TIACK = 0 (成功)
                    return new SecsMessage(2, 32) { SecsItem = Item.B((byte)0) };
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[S2F31] 时间解析失败: {ex.Message}");
                    return new SecsMessage(2, 32) { SecsItem = Item.B((byte)1) };
                }
            }
            catch
            {
                return new SecsMessage(2, 32) { SecsItem = Item.B((byte)1) };
            }
        }


        /// <summary>
        /// 处理S2F33 - Define Report   绑定rptid对应的vids
        /// </summary>
        private async Task<SecsMessage> ProcessS2F33Async(SecsMessage message)
        {
            await Task.CompletedTask;
            try
            {
                if (message.SecsItem == null || message.SecsItem.Format != SecsFormat.List)
                    return new SecsMessage(2, 34, false) { SecsItem = Item.U1(1) }; // 错误应答

                var root = message.SecsItem; // L[2]

                // 1️⃣ DataID
                var dataIdItem = root.Items[0];
                uint dataId = dataIdItem.FirstValueOrDefault<uint>();

                // 2️⃣ Report List
                var reportList = root.Items[1]; // L[n] of reports

                foreach (var report in reportList.Items)
                {
                    // 每个 report = L[2] { RPTID, VID_LIST }
                    var rptIdItem = report.Items[0];
                    var vidListItem = report.Items[1];

                    uint rptId = rptIdItem.FirstValueOrDefault<uint>();
                    var vids = new List<uint>();

                    foreach (var vidItem in vidListItem.Items)
                    {
                        uint vid = vidItem.FirstValueOrDefault<uint>();
                        vids.Add(vid);
                    }

                    // 存储到字典（若已存在则覆盖）
                    _reportVariables[rptId] = vids;

                    Console.WriteLine($"[S2F33] 绑定 RPTID={rptId}, VIDs=[{string.Join(",", vids)}]");
                }

                // 返回成功的应答 (S2F34)
                return new SecsMessage(2, 34, false) { SecsItem = Item.U1(0) };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[S2F33] Error: {ex.Message}");
                return new SecsMessage(2, 34, false) { SecsItem = Item.U1(1) };
            }
        }

        /// <summary>
        /// 处理S2F35 - Link Event Report
        /// </summary>
        private async Task<SecsMessage> ProcessS2F35Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                // 解析事件报告关联
                if (message.SecsItem != null && message.SecsItem.Format == SecsFormat.List)
                {
                    // 实现事件报告关联的解析和存储
                    var dataList = message.SecsItem.Items; // 最外层 List
                    foreach (var ceRptPair in dataList)
                    {
                        if (ceRptPair.Format != SecsFormat.List || ceRptPair.Items.Count() < 2)
                            continue;

                        var ceidItem = ceRptPair.Items[0];
                        var rptidItem = ceRptPair.Items[1];

                        if (ceidItem.Format != SecsFormat.U2 || rptidItem.Format != SecsFormat.U2)
                            continue;

                        //uint.TryParse(ceidItem.GetString(),out var ceid);
                        //uint.TryParse(rptidItem.GetString(), out var rptid);

                        uint ceid = ceidItem.FirstValueOrDefault<uint>();
                        uint rptid = rptidItem.FirstValueOrDefault<uint>();

                        _eventReportLinks[ceid] = rptid;//直接存字典里面

                        _logger?.Info($"S2F35 事件绑定解析: EventID={ceid} -> ReportID={rptid}");
                    }

                }

                return new SecsMessage(2, 36) { SecsItem = Item.U1(0) }; // LRACK - Acknowledge
            }
            catch
            {
                return new SecsMessage(2, 36) { SecsItem = Item.U1(1) }; // LRACK - Denied
            }
        }

        /// <summary>
        /// 处理S2F37 - Enable/Disable Event Report    -------by lrh
        /// </summary>
        private async Task<SecsMessage> ProcessS2F37Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                if (message.SecsItem != null && message.SecsItem.Format == SecsFormat.List)
                {
                    var root = message.SecsItem;

                    // ===== CEED (BOOLEAN) =====
                    bool enable = false;
                    var ceedItem = root[0];
                    switch (ceedItem.Format)
                    {
                        case SecsFormat.U1:
                            enable = ceedItem.FirstValueOrDefault<byte>() != 0;
                            break;
                        case SecsFormat.U2:
                            enable = ceedItem.FirstValueOrDefault<ushort>() != 0;
                            break;
                        case SecsFormat.U4:
                            enable = ceedItem.FirstValueOrDefault<uint>() != 0;
                            break;
                        default:
                            throw new NotSupportedException($"不支持的BOOLEAN格式: {ceedItem.Format}");
                    }

                    // ===== CEIDs 列表 =====
                    var ceidsList = root[1];
                    foreach (var ceidItem in ceidsList.Items)
                    {
                        uint ceid = 0;
                        switch (ceidItem.Format)
                        {
                            case SecsFormat.U1:
                                ceid = ceidItem.FirstValueOrDefault<byte>();
                                break;
                            case SecsFormat.U2:
                                ceid = ceidItem.FirstValueOrDefault<ushort>();
                                break;
                            case SecsFormat.U4:
                                ceid = ceidItem.FirstValueOrDefault<uint>();
                                break;
                            default:
                                throw new NotSupportedException($"不支持的CEID格式: {ceidItem.Format}");
                        }

                        if (_events.TryGetValue(ceid, out var evt))
                        {
                            evt.IsEnabled = enable;
                            Console.WriteLine($"[S2F37] CEID={ceid}, 设置 IsEnabled={enable}");
                        }
                    }
                }

                return new SecsMessage(2, 38) { SecsItem = Item.U1(0) }; // ERACK - Acknowledge
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[S2F37] 处理异常: {ex.Message}");
                return new SecsMessage(2, 38) { SecsItem = Item.U1(1) }; // ERACK - Denied
            }
        }


        /// <summary>
        /// 处理S2F41 - Remote Command ----------by lrh
        /// </summary>
        private async Task<SecsMessage> ProcessS2F41Async(SecsMessage message)
        {
            try
            {
                if (message.SecsItem != null && message.SecsItem.Format == SecsFormat.List)
                {
                    var root = message.SecsItem as Secs4Net.Item;

                    // 第一个元素: CMD 名称 (如 ABORT / CANCEL / INSTALL / PAUSE / REMOVE / RESUME)
                    string cmd = root.Items[0].GetString();

                    // 第二个元素: 参数列表 (L[n])
                    var paramList = root.Items[1];

                    var parameters = new Dictionary<string, object>();

                    foreach (var paramPair in paramList.Items)
                    {
                        string key = paramPair.Items[0].GetString();  // CPNAME
                        string val = paramPair.Items[1].GetString();  // CPVAL
                        parameters[key] = val;
                    }

                    Console.WriteLine($"[S2F41] RCMD={cmd}, 参数={string.Join(",", parameters.Select(p => $"{p.Key}={p.Value}"))}");

                    // ===== 转发到 /message 接口 =====
                    var request = new ClientMessageRequest
                    {
                        Function = cmd,
                        Parameters = parameters
                    };

                    using var client = new HttpClient();
                    var url = "http://localhost:9900/api/Stocker/message";

                    var json = System.Text.Json.JsonSerializer.Serialize(request);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    string result = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[S2F41] 已转发到 http_api/message 接口，接口响应: {result}");

                    // ===== S2F42 返回 =====
                    // HCACK=0 -> Accepted
                    var secsItem = Item.L(
                        Item.B(0x00), // HCACK=0
                        Item.L()      // 空参数错误列表
                    );

                    return new SecsMessage(2, 42, false) { SecsItem = secsItem };
                }

                // 格式错误 → HCACK=1 Denied
                var errItem = Item.L(
                    Item.B(0x01),
                    Item.L()
                );
                return new SecsMessage(2, 42, false) { SecsItem = errItem };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[S2F41] 处理异常: {ex.Message}");

                var secsItem = Item.L(
                    Item.B(0x05), // HCACK=5 Rejected
                    Item.L()
                );
                return new SecsMessage(2, 42, false) { SecsItem = secsItem };
            }
        }

        /// <summary>
        /// 处理S2F49 - Enhancde Remote Command    ----------by lrh
        /// </summary>
        private async Task<SecsMessage> ProcessS2F49Async(SecsMessage message)
        {
            try
            {
                string commandId = string.Empty;
                ushort priority = 0;
                string carrierId = string.Empty;
                string source = string.Empty;
                string dest = string.Empty;

                if (message.SecsItem != null && message.SecsItem.Format == SecsFormat.List)
                {
                    var root = message.SecsItem as Secs4Net.Item;

                    // ========== COMMANDINFO ==========
                    var commandInfoList = root.Items[3].Items[0];
                    var commandPairs = commandInfoList.Items[1];

                    foreach (var pair in commandPairs.Items)
                    {
                        string key = pair.Items[0].GetString();
                        var valueItem = pair.Items[1];

                        if (key == "COMMANDID")
                            commandId = valueItem.GetString();
                        else if (key == "PRIORITY")
                            priority = valueItem.FirstValueOrDefault<ushort>();
                    }

                    // ========== TRANSFERINFO ==========
                    var transferInfoList = root.Items[3].Items[1];
                    var transferPairs = transferInfoList.Items[1];

                    foreach (var pair in transferPairs.Items)
                    {
                        string key = pair.Items[0].GetString();
                        string val = pair.Items[1].GetString();

                        switch (key)
                        {
                            case "CARRIERID": carrierId = val; break;
                            case "SOURCE": source = val; break;
                            case "DEST": dest = val; break;
                        }
                    }

                    Console.WriteLine($"[S2F49] CommandID={commandId}, Priority={priority}, CarrierID={carrierId}, Source={source}, Dest={dest}");

                    // ===== 调用 /message POST 接口 =====
                    var request = new ClientMessageRequest
                    {
                        Function = "TRANSFER",
                        Parameters = new Dictionary<string, object>
                        {
                            { "COMMANDID", commandId },
                            { "PRIORITY", priority },
                            { "CARRIERID", carrierId },
                            { "SOURCE", source },
                            { "DEST", dest }
                        }
                    };

                    using var client = new HttpClient();
                    var url = "http://localhost:9900/api/Stocker/message";

                    var json = System.Text.Json.JsonSerializer.Serialize(request);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    string result = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[S2F49] 已转发到 http_api/message接口，接口响应: {result}");

                    // ====== 返回 S2F50 ======
                    // 假设调用成功 → HCACK = 0
                    var secsItem = Item.L(
                        Item.B(0x00), // HCACK=0 (Accepted)
                        Item.L()      // 空列表
                    );

                    return new SecsMessage(2, 50, false) { SecsItem = secsItem };
                }

                // 如果解析失败 → HCACK=3 (参数错误)，并返回错误参数
                var errorItem = Item.L(
                    Item.A("COMMANDID"),
                    Item.B(0x01) // CPACK = 错误码，可以自定义
                );
                var errorList = Item.L(errorItem);

                var errSecsItem = Item.L(
                    Item.B(0x03), // HCACK=3 Parameter Error
                    errorList
                );

                return new SecsMessage(2, 50, false) { SecsItem = errSecsItem };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[S2F49] 处理异常: {ex.Message}");

                var secsItem = Item.L(
                    Item.B(0x05), // HCACK=5 Rejected
                    Item.L()
                );

                return new SecsMessage(2, 50, false) { SecsItem = secsItem };
            }
        }


        /// <summary>
        /// 处理S6F15 - Event Report Request
        /// </summary>
        private async Task<SecsMessage> ProcessS6F15Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                // 获取请求的事件ID
                var requestedCeids = new List<uint>();
                if (message.SecsItem != null && message.SecsItem.Format == SecsFormat.List)
                {
                    for (int i = 0; i < message.SecsItem.Count; i++)
                    {
                        var item = message.SecsItem[i];
                        if (item.Format == SecsFormat.U4)
                        {
                            requestedCeids.Add(Convert.ToUInt32(item.ToString()));
                        }
                    }
                }

                // 构建事件报告响应
                var eventReports = new List<Item>();
                foreach (var ceid in requestedCeids)
                {
                    if (_events.ContainsKey(ceid))
                    {
                        // 构建事件报告数据
                        var reportData = new List<Item>();
                        if (_eventReportLinks.TryGetValue(ceid, out var reportId))
                        {
                            if (_reportVariables.TryGetValue(reportId, out var variables))
                            {
                                foreach (var vid in variables)
                                {
                                    var value = await GetVariableValueAsync(vid);
                                    reportData.Add(value);
                                }
                            }
                        }

                        eventReports.Add(Item.L(
                            Item.U4(ceid),
                            Item.L(reportData.ToArray())
                        ));
                    }
                }

                return new SecsMessage(6, 16)
                {
                    SecsItem = Item.L(eventReports.ToArray())
                };
            }
            catch (Exception ex)
            {
                _logger?.Error($"处理S6F15失败: {ex.Message}", message, ex);
                return new SecsMessage(6, 16) { SecsItem = Item.L() };
            }
        }

        /// <summary>
        /// 处理S6F19 - Individual Report Request
        /// </summary>
        private async Task<SecsMessage> ProcessS6F19Async(SecsMessage message)
        {
            await Task.CompletedTask;

            try
            {
                // 获取请求的报告ID
                var requestedRptids = new List<uint>();
                if (message.SecsItem != null && message.SecsItem.Format == SecsFormat.List)
                {
                    for (int i = 0; i < message.SecsItem.Count; i++)
                    {
                        var item = message.SecsItem[i];
                        if (item.Format == SecsFormat.U4)
                        {
                            requestedRptids.Add(Convert.ToUInt32(item.ToString()));
                        }
                    }
                }

                // 构建报告响应
                var reports = new List<Item>();
                foreach (var rptid in requestedRptids)
                {
                    if (_reportVariables.TryGetValue(rptid, out var variables))
                    {
                        var reportData = new List<Item>();
                        foreach (var vid in variables)
                        {
                            var value = await GetVariableValueAsync(vid);
                            reportData.Add(value);
                        }

                        reports.Add(Item.L(reportData.ToArray()));
                    }
                    else
                    {
                        reports.Add(Item.L()); // 空报告
                    }
                }

                return new SecsMessage(6, 20)
                {
                    SecsItem = Item.L(reports.ToArray())
                };
            }
            catch (Exception ex)
            {
                _logger?.Error($"处理S6F19失败: {ex.Message}", message, ex);
                return new SecsMessage(6, 20) { SecsItem = Item.L() };
            }
        }

        /// <summary>
        /// 处理未知消息
        /// </summary>
        private async Task<SecsMessage?> ProcessUnknownMessageAsync(SecsMessage message)
        {
            await Task.CompletedTask;

            _logger?.Warning($"收到未处理的消息: S{message.S}F{message.F}");

            // 对于未知的主要消息，返回S9F1 (Unrecognized Device ID)
            // 或者根据具体情况返回适当的错误消息
            return null;
        }
        public virtual async Task<Item> OnHostCommandAsync(string command, Item parameters) { await Task.CompletedTask; return Item.L(); }
        public virtual async Task<Item> OnHostEnhancedCommandAsync(string command, string objType, Item parameters) { await Task.CompletedTask; return Item.L(); }
        public virtual async Task<SecsMessage> OnReceiveMessageAsync(SecsMessage message) { await Task.CompletedTask; return new SecsMessage(9, 1); }

        // PostEvent 方法
        public virtual void PostEvent(uint eventId, Item eventData = null)
        {
            // 默认实现：发送事件报告
            try
            {
                var eventMessage = new SecsMessage(6, 11)
                {
                    SecsItem = Item.L(
                        Item.U4(eventId),
                        eventData
                    )
                };
                // 这里应该发送事件，但在基类中只是空实现
            }
            catch
            {
                // 忽略错误
            }
        }

        public async IAsyncEnumerable<PrimaryMessageWrapper> GetPrimaryMessageAsync(CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask;
            yield break; // 简化实现，不返回任何消息
        }

        // 数据加载方法
        public async Task<bool> LoadDVAsync(IEnumerable<DVItem> items)
        {
            await Task.CompletedTask;
            try
            {
                _dataVariables.Clear();
                foreach (var item in items)
                {
                    _dataVariables[item.Id] = item;
                }
                _logger?.Info($"已加载 {_dataVariables.Count} 个数据变量(DV)");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"加载数据变量失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> LoadSVAsync(IEnumerable<SVItem> items)
        {
            await Task.CompletedTask;
            try
            {
                _statusVariables.Clear();
                foreach (var item in items)
                {
                    _statusVariables[item.Id] = item;
                }
                _logger?.Info($"已加载 {_statusVariables.Count} 个状态变量(SV)");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"加载状态变量失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> LoadECAsync(IEnumerable<ECItem> items)
        {
            await Task.CompletedTask;
            try
            {
                _equipmentConstants.Clear();
                foreach (var item in items)
                {
                    _equipmentConstants[item.Id] = item;
                }
                _logger?.Info($"已加载 {_equipmentConstants.Count} 个设备常数(EC)");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"加载设备常数失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> LoadEventAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    _logger?.Warning($"事件定义文件不存在: {filePath}");
                    return false;
                }

                var lines = await File.ReadAllLinesAsync(filePath);
                var events = new List<EventItem>();

                // 跳过标题行
                for (int i = 1; i < lines.Length; i++)
                {
                    var parts = lines[i].Split(',');
                    if (parts.Length >= 3)
                    {
                        if (uint.TryParse(parts[0], out uint id) && bool.TryParse(parts[2], out bool enabled))
                        {
                            // TODO:需要测试确认
                            events.Add(new EventItem(id, parts[1].Trim('"'), enabled, "", new List<uint> { }));
                        }
                    }
                }

                return await LoadEventAsync(events);
            }
            catch (Exception ex)
            {
                _logger?.Error($"从文件加载事件定义失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> LoadEventAsync(IEnumerable<EventItem> items)
        {
            await Task.CompletedTask;
            try
            {
                _events.Clear();
                foreach (var item in items)
                {
                    _events[item.Id] = item;
                    foreach (var vid in item.ReportIds)
                    {
                        LinkEventReport(item.Id, vid);
                    }
                }
                _logger?.Info($"已加载 {_events.Count} 个事件定义");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"加载事件定义失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> LoadAlarmAsync(IEnumerable<AlarmItem> items)
        {
            await Task.CompletedTask;
            try
            {
                _alarms.Clear();
                foreach (var item in items)
                {
                    _alarms[item.Id] = item;
                }
                _logger?.Info($"已加载 {_alarms.Count} 个报警定义");
                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"加载报警定义失败: {ex.Message}", null, ex);
                return false;
            }
        }

        /// <summary>
        /// 发送事件报告
        /// 根据 SEMI E5 GEM 标准实现事件报告功能
        /// </summary>
        /// <param name="eventId">事件ID (CEID - Collection Event ID)</param>
        /// <param name="eventData">事件特定数据（可选，如果为null则根据eventId动态生成）</param>
        public async Task PostEventAsync(uint eventId, Item? eventData = null)
        {
            try
            {
                // 1. 验证事件是否存在且启用
                if (!_events.TryGetValue(eventId, out var eventItem))
                {
                    _logger?.Warning($"事件未定义: EventID={eventId}");
                    return;
                }

                if (!eventItem.IsEnabled)
                {
                    _logger?.Debug($"事件未启用，跳过发送: EventID={eventId}, Name={eventItem.Name}");
                    return;
                }

                // 2. 检查连接状态
                if (Connection == null || Connection.State != ConnectionState.Selected)
                {
                    _logger?.Warning($"连接未建立或未选择，无法发送事件: EventID={eventId}, ConnectionState={Connection?.State}");
                    return;
                }

                // 3. 如果没有提供eventData，则根据eventId动态生成
                if (eventData == null|| eventData == Item.L())
                {
                    eventData = GenerateEventData(eventId, eventItem);

                    if (eventData == null)
                    {
                        throw new Exception($"事件 {eventId} 生成的事件数据为空");
                    }
                    _logger?.Debug($"为事件 {eventId} 动态生成了事件数据");
                }

                // 4. 收集事件报告数据
                //var reportData = await CollectEventReportDataAsync(eventId, eventData);

                // 5. 发送 S6F11 事件报告
                await SendEventReportAsync(eventId, eventData);

                // 6. 触发事件通知
                EventPosted?.Invoke(this, eventId);

                _logger?.Info($"事件发送成功: EventID={eventId}, Name={eventItem.Name}, Description={eventItem.Description}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送事件失败: EventID={eventId}, {ex.Message}", null, ex);
                throw; // 重新抛出异常，让调用者知道发送失败
            }
        }

        /// <summary>
        /// ceid绑定的Rptid
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="reportId"></param>
        public void LinkEventReport(uint eventId, uint reportId)
        {
            try
            {
                _eventReportLinks[eventId] = reportId;
                _logger?.Info($"事件与报告关联: EventID={eventId} -> ReportID={reportId}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"关联事件与报告失败: EventID={eventId}, ReportID={reportId}, {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 添加 reportid 绑定的 Vid
        /// </summary>
        /// <param name="reportId"></param>
        /// <param name="vid"></param>
        public void ReportAppendVID(uint reportId, uint vid)
        {
            try
            {
                if (!_reportVariables.ContainsKey(reportId))
                {
                    _reportVariables[reportId] = new List<uint>();
                }

                if (!_reportVariables[reportId].Contains(vid))
                {
                    _reportVariables[reportId].Add(vid);
                    _logger?.Info($"变量已添加到报告: ReportID={reportId}, VID={vid}");
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"添加变量到报告失败: ReportID={reportId}, VID={vid}, {ex.Message}", null, ex);
            }
        }

        public async Task ClearAlarmAsync(uint alarmId, string? alarmText = null)
        {
            try
            {
                if (_activeAlarms.Contains(alarmId))
                {
                    _activeAlarms.Remove(alarmId);

                    // 发送S5F1报警清除
                    await SendAlarmReportAsync(alarmId, false, alarmText);

                    AlarmCleared?.Invoke(this, alarmId);
                    _logger?.Info($"报警已清除: AlarmID={alarmId}, Text={alarmText}");
                }
                else
                {
                    _logger?.Warning($"尝试清除不存在的报警: AlarmID={alarmId}");
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"清除报警失败: AlarmID={alarmId}, {ex.Message}", null, ex);
            }
        }

        public async Task PostAlarmAsync(uint alarmId, string? alarmText = null, Item? alarmData = null)
        {
            try
            {
                if (!_alarms.TryGetValue(alarmId, out var alarmItem) || !alarmItem.IsEnabled)
                {
                    _logger?.Warning($"报警未定义或未启用: AlarmID={alarmId}");
                    return;
                }

                if (!_activeAlarms.Contains(alarmId))
                {
                    _activeAlarms.Add(alarmId);

                    // 发送S5F1报警报告
                    await SendAlarmReportAsync(alarmId, true, alarmText ?? alarmItem.Description, alarmData);

                    AlarmPosted?.Invoke(this, alarmId);
                    _logger?.Info($"报警已发送: AlarmID={alarmId}, Name={alarmItem.Name}, Text={alarmText}");
                }
                else
                {
                    _logger?.Warning($"报警已存在，忽略重复发送: AlarmID={alarmId}");
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送报警失败: AlarmID={alarmId}, {ex.Message}", null, ex);
            }
        }

        // GEM 控制方法
        public async Task StartGEMAsync()
        {
            try
            {
                _logger?.Info("启动GEM服务");

                // 首先初始化默认变量
                await InitializeDefaultVariablesAsync();

                // 然后启动SECS连接
                _logger?.Info("正在尝试建立SECS连接... ... ...");
                await ConnectAsync();

                _logger?.Info("GEM服务启动完成");
            }
            catch (Exception ex)
            {
                _logger?.Error($"启动GEM服务失败: {ex.Message}", null, ex);
                throw;
            }
        }
        public async Task StartGEMServerAsync()
        {
            try
            {
                _logger?.Info("启动GEM服务");

                // 首先初始化默认变量
                await InitializeDefaultVariablesAsync();

                // 然后启动SECS连接
                _logger?.Info("正在建立SECS连接...");
                await ConnectAsync();

                _logger?.Info("GEM服务启动完成");
            }
            catch (Exception ex)
            {
                _logger?.Error($"启动GEM服务失败: {ex.Message}", null, ex);
                throw;
            }
        }
        public async Task StopGEMAsync()
        {
            try
            {
                _logger?.Info("停止GEM服务");

                // 取消消息处理循环
                _cancellationTokenSource?.Cancel();

                // 断开连接
                Disconnect();

                // 发送离线事件
                await SwitchOfflineAsync();

                _logger?.Info("GEM服务已停止");
            }
            catch (Exception ex)
            {
                _logger?.Error($"停止GEM服务失败: {ex.Message}", null, ex);
            }
        }

        public async Task<bool> SwitchOfflineAsync()
        {
            await Task.CompletedTask;
            try
            {
                var previousState = ControlState;
                ControlState = (int)Proj.API.ControlState.OfflineEquipment;
                IsOnline = false;

                _logger?.Info($"设备状态切换: {(Proj.API.ControlState)previousState} -> OfflineEquipment");

                // 发送状态变化事件
                await PostEventAsync(1, Item.L(
                    Item.U1((byte)previousState),
                    Item.U1((byte)ControlState)
                ));

                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"切换到离线状态失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> SwitchOnlineAsync()
        {
            await Task.CompletedTask;
            try
            {
                var previousState = ControlState;
                ControlState = IsLocal ? (int)Proj.API.ControlState.OnlineLocal : (int)Proj.API.ControlState.OnlineRemote;
                IsOnline = true;

                _logger?.Info($"设备状态切换: {(Proj.API.ControlState)previousState} -> {(Proj.API.ControlState)ControlState}");

                // 发送状态变化事件
                await PostEventAsync(2, Item.L(
                    Item.U1((byte)previousState),
                    Item.U1((byte)ControlState)
                ));

                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"切换到在线状态失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> SwitchLocalAsync()
        {
            await Task.CompletedTask;
            try
            {
                var previousState = ControlState;
                IsLocal = true;

                if (IsOnline)
                {
                    ControlState = (int)Proj.API.ControlState.OnlineLocal;

                    _logger?.Info($"设备状态切换: {(Proj.API.ControlState)previousState} -> OnlineLocal");

                    // 发送状态变化事件
                    await PostEventAsync(3, Item.L(
                        Item.U1((byte)previousState),
                        Item.U1((byte)ControlState)
                    ));
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"切换到本地控制失败: {ex.Message}", null, ex);
                return false;
            }
        }

        public async Task<bool> SwitchRemoteAsync()
        {
            await Task.CompletedTask;
            try
            {
                var previousState = ControlState;
                IsLocal = false;

                if (IsOnline)
                {
                    ControlState = (int)Proj.API.ControlState.OnlineRemote;

                    _logger?.Info($"设备状态切换: {(Proj.API.ControlState)previousState} -> OnlineRemote");

                    // 发送状态变化事件
                    await PostEventAsync(4, Item.L(
                        Item.U1((byte)previousState),
                        Item.U1((byte)ControlState)
                    ));
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger?.Error($"切换到远程控制失败: {ex.Message}", null, ex);
                return false;
            }
        }

        /// <summary>
        /// 初始化默认变量
        /// 从 test-data-config.json 文件加载配置数据
        /// </summary>
        public async Task InitializeDefaultVariablesAsync()
        {
            await Task.CompletedTask;

            try
            {
                // 从配置文件加载数据
                var configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config", "test-data-config.json");
                var testDataConfig = Models.TestDataConfig.LoadFromFile(configFilePath);

                // 初始化状态变量 (SV)
                if (testDataConfig.StatusVariables.Any())
                {
                    var svItems = testDataConfig.StatusVariables
                        .Select(Helpers.ConfigDataHelper.ToSVItem)
                        .ToList();

                    // 特殊处理控制状态变量
                    var controlStateItem = svItems.FirstOrDefault(sv => sv.Name == "ControlState");
                    if (controlStateItem != null)
                    {
                        controlStateItem.Value = ControlState;
                    }

                    await LoadSVAsync(svItems);
                    _logger?.Info($"从配置文件加载了 {svItems.Count} 个状态变量");
                }

                // 初始化数据变量 (DV)
                if (testDataConfig.DataVariables.Any())
                {
                    var dvItems = testDataConfig.DataVariables
                        .Select(Helpers.ConfigDataHelper.ToDVItem)
                        .ToList();

                    // 特殊处理设备名称
                    var eqpNameItem = dvItems.FirstOrDefault(dv => dv.Name == "EqpName");
                    if (eqpNameItem != null)
                    {
                        eqpNameItem.Value = MDLN;
                    }

                    await LoadDVAsync(dvItems);
                    _logger?.Info($"从配置文件加载了 {dvItems.Count} 个数据变量");
                }

                // 初始化设备常数 (EC)
                if (testDataConfig.EquipmentConstants.Any())
                {
                    var ecItems = testDataConfig.EquipmentConstants
                        .Select(Helpers.ConfigDataHelper.ToECItem)
                        .ToList();

                    await LoadECAsync(ecItems);
                    _logger?.Info($"从配置文件加载了 {ecItems.Count} 个设备常数");
                }

                // 初始化事件 (Event)
                if (testDataConfig.Events.Any())
                {
                    var eventItems = testDataConfig.Events
                        .Select(Helpers.ConfigDataHelper.ToEventItem)
                        .ToList();
                    await LoadEventAsync(eventItems);
                    _logger?.Info($"从配置文件加载了 {eventItems.Count} 个事件");
                }

                // 初始化上报（Report） ---by lrh
                if (testDataConfig.Reports.Any())
                {
                    var reportItems = testDataConfig.Reports;
                    foreach (var report in reportItems)
                    {
                        foreach (var vid in report.VariableIds)
                        {
                            ReportAppendVID(report.Id, vid);
                        }
                    }
                }

                _logger?.Info("从配置文件初始化默认变量完成");
            }
            catch (Exception ex)
            {
                _logger?.Error($"从配置文件初始化默认变量失败: {ex.Message}", null, ex);

                // 如果配置文件加载失败，使用硬编码的基本配置作为后备
                await InitializeFallbackVariablesAsync();
            }
        }

        /// <summary>
        /// 初始化后备变量（硬编码方式）
        /// 当配置文件加载失败时使用
        /// </summary>
        private async Task InitializeFallbackVariablesAsync()
        {
            try
            {
                _logger?.Info("使用后备方式初始化基本变量");

                // 初始化基本状态变量
                var fallbackSVs = new List<SVItem>
                {
                    new(1, "ControlState", ControlState),
                    new(2, "PreviousControlState", 1),
                    new(3, "EventsEnabled", true),
                    new(4, "AlarmsEnabled", true),
                    new(5, "Clock", DateTime.Now.ToString("yyyyMMddHHmmss"))
                };

                await LoadSVAsync(fallbackSVs);

                // 初始化基本数据变量
                var fallbackDVs = new List<DVItem>
                {
                    new(1, "EquipmentName", MDLN),
                    new(2, "SoftwareRevision", SoftRev),
                    new(3, "EquipmentState", "Online")
                };

                await LoadDVAsync(fallbackDVs);

                // 初始化基本设备常数
                var fallbackECs = new List<ECItem>
                {
                    new(1, "HeartbeatInterval", 30),
                    new(2, "MaxConnections", 10),
                    new(3, "LogLevel", 2)
                };

                await LoadECAsync(fallbackECs);

                _logger?.Info("后备变量初始化完成");
            }
            catch (Exception ex)
            {
                _logger?.Error($"后备变量初始化失败: {ex.Message}", null, ex);
            }
        }

        #region SEMI上报功能扩展

        /// <summary>
        /// 发送载体事件上报
        /// </summary>
        /// <param name="carrierId">载体ID</param>
        /// <param name="portId">端口ID</param>
        /// <param name="eventType">事件类型（到达、离开等）</param>
        public async Task PostCarrierEventAsync(string carrierId, string portId, string eventType)
        {
            try
            {
                var eventData = Item.L(
                    Item.A(carrierId),
                    Item.A(portId),
                    Item.A(eventType),
                    Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                );

                await PostEventAsync(100, eventData); // 假设100为载体事件ID
                _logger?.Info($"载体事件已发送: CarrierID={carrierId}, Port={portId}, Type={eventType}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送载体事件失败: {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 发送搬送事件上报
        /// </summary>
        /// <param name="transferId">搬送ID</param>
        /// <param name="sourcePort">源端口</param>
        /// <param name="destPort">目标端口</param>
        /// <param name="status">搬送状态</param>
        public async Task PostTransferEventAsync(string transferId, string sourcePort, string destPort, string status)
        {
            try
            {
                var eventData = Item.L(
                    Item.A(transferId),
                    Item.A(sourcePort),
                    Item.A(destPort),
                    Item.A(status),
                    Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                );

                await PostEventAsync(200, eventData); // 假设200为搬送事件ID
                _logger?.Info($"搬送事件已发送: TransferID={transferId}, {sourcePort}->{destPort}, Status={status}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送搬送事件失败: {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 发送端口状态事件上报
        /// </summary>
        /// <param name="portId">端口ID</param>
        /// <param name="portStatus">端口状态</param>
        /// <param name="accessMode">访问模式</param>
        public async Task PostPortEventAsync(string portId, string portStatus, string accessMode)
        {
            try
            {
                var eventData = Item.L(
                    Item.A(portId),
                    Item.A(portStatus),
                    Item.A(accessMode),
                    Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                );

                await PostEventAsync(300, eventData); // 假设300为端口事件ID
                _logger?.Info($"端口事件已发送: PortID={portId}, Status={portStatus}, AccessMode={accessMode}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送端口事件失败: {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 发送设备单元报警事件
        /// </summary>
        /// <param name="unitId">单元ID</param>
        /// <param name="alarmCode">报警代码</param>
        /// <param name="alarmText">报警文本</param>
        /// <param name="isSet">是否为设置报警（true）还是清除报警（false）</param>
        public async Task PostUnitAlarmEventAsync(string unitId, uint alarmCode, string alarmText, bool isSet)
        {
            try
            {
                var eventData = Item.L(
                    Item.A(unitId),
                    Item.U4(alarmCode),
                    Item.A(alarmText),
                    Item.Boolean(isSet),
                    Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                );

                if (isSet)
                {
                    await PostAlarmAsync(alarmCode, $"{unitId}: {alarmText}", eventData);
                }
                else
                {
                    await ClearAlarmAsync(alarmCode, $"{unitId}: {alarmText}");
                }

                _logger?.Info($"单元报警事件已发送: UnitID={unitId}, AlarmCode={alarmCode}, IsSet={isSet}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送单元报警事件失败: {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 发送ID读写事件上报
        /// </summary>
        /// <param name="carrierId">载体ID</param>
        /// <param name="readerId">读写器ID</param>
        /// <param name="operation">操作类型（读取、写入）</param>
        /// <param name="result">操作结果</param>
        public async Task PostIDREventAsync(string carrierId, string readerId, string operation, string result)
        {
            try
            {
                var eventData = Item.L(
                    Item.A(carrierId),
                    Item.A(readerId),
                    Item.A(operation),
                    Item.A(result),
                    Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                );

                await PostEventAsync(400, eventData); // 假设400为ID读写事件ID
                _logger?.Info($"ID读写事件已发送: CarrierID={carrierId}, Reader={readerId}, Operation={operation}, Result={result}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送ID读写事件失败: {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 发送手动操作事件上报
        /// </summary>
        /// <param name="operatorId">操作员ID</param>
        /// <param name="operation">操作内容</param>
        /// <param name="targetObject">操作对象</param>
        public async Task PostManualOperationEventAsync(string operatorId, string operation, string targetObject)
        {
            try
            {
                var eventData = Item.L(
                    Item.A(operatorId),
                    Item.A(operation),
                    Item.A(targetObject),
                    Item.A(DateTime.Now.ToString("yyyyMMddHHmmss"))
                );

                await PostEventAsync(500, eventData); // 假设500为手动操作事件ID
                _logger?.Info($"手动操作事件已发送: Operator={operatorId}, Operation={operation}, Target={targetObject}");
            }
            catch (Exception ex)
            {
                _logger?.Error($"发送手动操作事件失败: {ex.Message}", null, ex);
            }
        }

        /// <summary>
        /// 批量更新状态变量并发送事件
        /// </summary>
        /// <param name="updates">状态变量更新列表</param>
        public async Task BatchUpdateStatusVariablesAsync(Dictionary<uint, object> updates)
        {
            try
            {
                var updatedVariables = new List<Item>();

                foreach (var update in updates)
                {
                    if (_statusVariables.TryGetValue(update.Key, out var sv))
                    {
                        var oldValue = sv.Value;
                        sv.Value = update.Value;

                        updatedVariables.Add(Item.L(
                            Item.U4(update.Key),
                            ConvertValueToSecsItem(oldValue),
                            ConvertValueToSecsItem(update.Value)
                        ));
                    }
                }

                if (updatedVariables.Count > 0)
                {
                    var eventData = Item.L(updatedVariables.ToArray());
                    await PostEventAsync(600, eventData); // 假设600为批量状态更新事件ID
                    _logger?.Info($"批量状态变量更新事件已发送: 更新了{updatedVariables.Count}个变量");
                }
            }
            catch (Exception ex)
            {
                _logger?.Error($"批量更新状态变量失败: {ex.Message}", null, ex);
            }
        }

        #endregion

        /// <summary>
        /// 生成上报内容，老后端使用SecsLiteNet库中的 makeEventReportItem（） 方法 ------by lrh
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="ev"></param>
        /// <returns></returns>
        private Item GenerateEventData(uint eventId, EventItem ev)
        {
            try
            {
                //在 Secs4Net 里，Item 是不可变对象，不可以new也不像老版本 SecsItem 可以 .Add()。
                //新版 Item.L() 的设计就是一次性把子项都构造进去，而不是事后再追加。

                var rptList = new List<Item>();

                lock (_eventReportLinks)
                {
                    if (!_eventReportLinks.ContainsKey(eventId))
                    {
                        // 没有对应的事件，只返回 DATAID 和 CEID
                        return Item.L(
                            Item.U4(0),
                            Item.U2((ushort)ev.Id),
                            Item.L() // 空的 RPTLIST
                        );
                    }

                    uint rptId = _eventReportLinks[eventId];

                    var rptVarList = new List<Item>();

                    lock (_reportVariables)
                    {
                        if (!_reportVariables.ContainsKey(rptId))
                        {
                            // Undefined Report ID
                            return Item.L(
                                Item.U4(0),
                                Item.U2((ushort)ev.Id),
                                Item.L() // 空的 RPTLIST
                            );
                        }

                        var rpt = _reportVariables[rptId];//获取rptid集合
                        foreach (var vid in rpt)
                        {
                            var _item = OnGetDVAsync(vid).GetAwaiter().GetResult(); //获取对应vid的数据
                            if (_item == null)
                            {
                                // TODO: error report
                                return null;
                            }

                            rptVarList.Add(_item);
                        }
                    }

                    // 一个 RPT = <RPTID, <VLIST>>
                    rptList.Add(
                        Item.L(
                            Item.U2((ushort)rptId),
                            Item.L(rptVarList)
                        )
                    );
                }

                //最后直接拼一个Item返回出去
                // S6F11 Event Report 格式: <DATAID, CEID, RPTLIST>
                return Item.L(
                    Item.U4(0),
                    Item.U2((ushort)ev.Id),
                    Item.L(rptList)
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine("生成上报内容 GenerateEventData 出错: " + ex);
                return null;
            }
        }



        public void Dispose()
        {
            if (!_disposed)
            {
                Console.WriteLine("[DEBUG] 开始释放 GemEquipmentImpl 资源...");

                // 取消操作
                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource?.Dispose();

                // 取消事件订阅
                if (Connection != null)
                {
                    Connection.ConnectionChanged -= OnConnectionStateChanged;
                }

                // 销毁连接对象
                SecsGem?.Dispose();
                Connection?.DisposeAsync();

                _disposed = true;
                Console.WriteLine("[DEBUG] GemEquipmentImpl 资源释放完成");
            }
            GC.SuppressFinalize(this);
        }


    }

    #region Secs4Net专用日志类

    /// <summary>
    /// GEM 设备专用的 SECS 日志记录器包装器
    /// 包装外部传入的 ISecsGemLogger 并添加事件触发功能
    /// </summary>
    public sealed class GemSecsLoggerWrapper : Secs4Net.ISecsGemLogger
    {
        private readonly Secs4Net.ISecsGemLogger _innerLogger;
        private readonly GemEquipmentImpl _gemEquipment;

        public GemSecsLoggerWrapper(GemEquipmentImpl gemEquipment, Secs4Net.ISecsGemLogger innerLogger)
        {
            _gemEquipment = gemEquipment ?? throw new ArgumentNullException(nameof(gemEquipment));
            _innerLogger = innerLogger ?? throw new ArgumentNullException(nameof(innerLogger));
        }

        public void MessageIn(SecsMessage msg, int id)
        {
            // 调用内部日志记录器
            _innerLogger.MessageIn(msg, id);

            // 触发消息接收事件
            _gemEquipment.OnMessageReceived(msg);
        }

        public void MessageOut(SecsMessage msg, int id)
        {
            // 调用内部日志记录器
            _innerLogger.MessageOut(msg, id);

            // 触发消息发送事件
            _gemEquipment.OnMessageSent(msg);
        }

        public void Info(string msg) => _innerLogger.Info(msg);
        public void Warning(string msg) => _innerLogger.Warning(msg);
        public void Error(string msg, SecsMessage? message, Exception? ex) => _innerLogger.Error(msg, message, ex);
        public void Debug(string msg) => _innerLogger.Debug(msg);
    }

    /// <summary>
    /// GEM 设备专用的 SECS 日志记录器
    /// 包装 SecsLogger 并添加事件触发功能
    /// </summary>
    public sealed class GemSecsLogger : Secs4Net.ISecsGemLogger
    {
        private readonly SecsLogger _innerLogger;
        private readonly GemEquipmentImpl _gemEquipment;

        public GemSecsLogger(GemEquipmentImpl gemEquipment)
        {
            _gemEquipment = gemEquipment ?? throw new ArgumentNullException(nameof(gemEquipment));
            _innerLogger = new SecsLogger();
        }

        public void MessageIn(SecsMessage msg, int id)
        {
            // 调用内部日志记录器
            _innerLogger.MessageIn(msg, id);

            // 触发消息接收事件
            _gemEquipment.OnMessageReceived(msg);
        }

        public void MessageOut(SecsMessage msg, int id)
        {
            // 调用内部日志记录器
            _innerLogger.MessageOut(msg, id);

            // 触发消息发送事件
            _gemEquipment.OnMessageSent(msg);
        }

        public void Info(string msg) => _innerLogger.Info(msg);
        public void Warning(string msg) => _innerLogger.Warning(msg);
        public void Error(string msg, SecsMessage? message, Exception? ex) => _innerLogger.Error(msg, message, ex);
        public void Debug(string msg) => _innerLogger.Debug(msg);
    }

    /// <summary>
    /// SECS/GEM 日志记录器实现
    /// 使用 Proj.Log.Logger 进行日志记录
    /// </summary>
    public sealed class SecsLogger : Secs4Net.ISecsGemLogger
    {
        private readonly Proj.Log.Logger _logger;

        /// <summary>
        /// 构造函数
        /// </summary>
        public SecsLogger()
        {
            _logger = Proj.Log.Logger.Instance;
        }

        /// <summary>
        /// 记录接收到的SECS消息
        /// </summary>
        /// <param name="msg">SECS消息</param>
        /// <param name="id">消息ID</param>
        public void MessageIn(SecsMessage msg, int id)
        {
            try
            {
                var logMessage = $"[SECS消息接收] ID:{id} S{msg.S}F{msg.F} " +
                               $"ReplyExpected:{msg.ReplyExpected} " +
                               $"Data:{FormatSecsData(msg.SecsItem)}";

                _logger.Info(logMessage);
            }
            catch (Exception ex)
            {
                // 避免日志记录本身出错影响主流程
                Console.WriteLine($"[SecsLogger] MessageIn 日志记录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 记录发送的SECS消息
        /// </summary>
        /// <param name="msg">SECS消息</param>
        /// <param name="id">消息ID</param>
        public void MessageOut(SecsMessage msg, int id)
        {
            try
            {
                var logMessage = $"[SECS消息发送] ID:{id} S{msg.S}F{msg.F} " +
                               $"ReplyExpected:{msg.ReplyExpected} " +
                               $"Data:{FormatSecsData(msg.SecsItem)}";

                _logger.Info(logMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SecsLogger] MessageOut 日志记录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 记录信息日志
        /// </summary>
        /// <param name="msg">日志消息</param>
        public void Info(string msg)
        {
            try
            {
                var logMessage = $"[SECS信息] {msg}";
                _logger.OperationLog(logMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SecsLogger] Info 日志记录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 记录警告日志
        /// </summary>
        /// <param name="msg">日志消息</param>
        public void Warning(string msg)
        {
            try
            {
                var logMessage = $"[SECS警告] {msg}";
                _logger.AlarmLog(logMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SecsLogger] Warning 日志记录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="msg">错误消息</param>
        /// <param name="message">相关的SECS消息</param>
        /// <param name="ex">异常信息</param>
        public void Error(string msg, SecsMessage? message, Exception? ex)
        {
            try
            {
                var logMessage = $"[SECS错误] {msg}";

                if (message != null)
                {
                    logMessage += $" | 消息: S{message.S}F{message.F}";
                }

                if (ex != null)
                {
                    logMessage += $" | 异常: {ex.Message}";
                    logMessage += $" | 堆栈: {ex.StackTrace}";
                }

                _logger.ExceptionLog(logMessage);
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"[SecsLogger] Error 日志记录失败: {logEx.Message}");
            }
        }

        /// <summary>
        /// 记录调试日志
        /// </summary>
        /// <param name="msg">调试消息</param>
        public void Debug(string msg)
        {
            try
            {
                var logMessage = $"[SECS调试] {msg}";
                _logger.Debug(logMessage);

                // 同时输出到控制台便于调试
                Console.WriteLine($"[DEBUG] {DateTime.Now:HH:mm:ss.fff} {msg}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SecsLogger] Debug 日志记录失败: {ex.Message}");
            }
        }



        /// <summary>
        /// 格式化SECS数据项为字符串
        /// </summary>
        /// <param name="item">SECS数据项</param>
        /// <returns>格式化后的字符串</returns>
        private string FormatSecsData(Item? item)
        {
            if (item == null)
                return "null";

            try
            {
                // 根据数据类型进行格式化
                return item.Format switch
                {
                    SecsFormat.List => $"List[{item.Count}]",
                    SecsFormat.ASCII => $"ASCII:\"{item}\"",
                    SecsFormat.Binary => $"Binary[{item.Count}]",
                    SecsFormat.Boolean => $"Boolean:{item}",
                    SecsFormat.I1 => $"I1:{item}",
                    SecsFormat.I2 => $"I2:{item}",
                    SecsFormat.I4 => $"I4:{item}",
                    SecsFormat.I8 => $"I8:{item}",
                    SecsFormat.U1 => $"U1:{item}",
                    SecsFormat.U2 => $"U2:{item}",
                    SecsFormat.U4 => $"U4:{item}",
                    SecsFormat.U8 => $"U8:{item}",
                    SecsFormat.F4 => $"F4:{item}",
                    SecsFormat.F8 => $"F8:{item}",
                    _ => $"{item.Format}[{item.Count}]"
                };
            }
            catch (Exception ex)
            {
                return $"FormatError:{ex.Message}";
            }
        }
    }
    #endregion
}
