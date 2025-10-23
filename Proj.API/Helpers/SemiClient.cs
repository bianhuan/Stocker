using Proj.Log;
using Secs4Net;
using System.Configuration;
using System.Text;


/*
 * 这是semi客户端实用工具
 */
namespace Proj.API.Helpers
{
    public class SemiClient
    {
        #region 参数变量
        private readonly IGemEquipment _gemEquipment = null;
        private Logger Logger = Logger.Instance;
        #endregion

        #region 构造函数
        public SemiClient()
        {

            try
            {
                Logger.Info("📦 创建服务容器和依赖注入...");

                // 创建服务容器
                //_gemEquipment = new ServiceCollection().AddSecsGemServices()
                //                                                        .BuildServiceProvider()
                //                                                        .GetRequiredService<IGemEquipment>();

                var IpAddress = ConfigurationManager.AppSettings["RemoteIP"].ToString();
                var Port = int.Parse(ConfigurationManager.AppSettings["RemotePort"].ToString());
                var DeviceId = ushort.Parse(ConfigurationManager.AppSettings["RemoteDeviceID"].ToString());
                int socketReceiveBufferSize = int.Parse(ConfigurationManager.AppSettings["SocketReceiveBufferSize"].ToString()); // 默认Socket接收缓冲区大小
                _gemEquipment = new GemEquipmentImpl(true,IpAddress,Port, socketReceiveBufferSize, DeviceId);

                // 注册连接状态变化事件
                _gemEquipment.ConnectionChanged += OnConnectionChanged;
                Logger.Info("📡 已注册连接状态变化事件处理器");

                // 输出详细的设备信息
                Logger.Info("📋 GEM设备详细信息:");
                Logger.Info($"   - MDLN (设备型号): {_gemEquipment.MDLN ?? "未设置"}");
                Logger.Info($"   - SoftRev (软件版本): {_gemEquipment.SoftRev ?? "未设置"}");
                Logger.Info($"   - 设备类型: {_gemEquipment.GetType().FullName}");

                if (_gemEquipment.Option?.Value != null)
                {
                    var option = _gemEquipment.Option.Value;
                    option.IsActive = true; // 设置为主动连接模式
                    Logger.Info("🔧 连接配置信息:");
                    Logger.Info($"   - DeviceId: {option.DeviceId}");
                    Logger.Info($"   - Port: {option.Port}");
                    Logger.Info($"   - IsActive模式: {option.IsActive}");
                    Logger.Info($"   - IP地址: {option.IpAddress ?? "未设置"}");
                    Logger.Info($"   - Socket缓冲区大小: {option.SocketReceiveBufferSize}字节");
                    Logger.Info($"   - T3超时: {option.T3}ms");
                    Logger.Info($"   - T5超时: {option.T5}ms");
                    Logger.Info($"   - T6超时: {option.T6}ms");
                    Logger.Info($"   - T7超时: {option.T7}ms");
                    Logger.Info($"   - T8超时: {option.T8}ms");
                }
                else
                {
                    Logger.Warning("⚠️ 连接配置选项为空");
                }

                Logger.Info("✅ SemiClient初始化完成");
            }
            catch (Exception ex)
            {
                Logger.Error($"❌ SemiClient初始化失败: {ex.Message}{Environment.NewLine}{ex.StackTrace}");
            }
        }
        #endregion

        #region 连接主机
        public async Task ConnectAsync()
        {
            if (_gemEquipment == null)
            {
                Logger.Error("❌ GEM设备未初始化，无法连接");
                return;
            }

            try
            {
                Logger.Info("🔌 开始连接到GEM设备...");
                Logger.Info($"📋 连接参数:");
                
                if (_gemEquipment.Option?.Value != null)
                {
                    var option = _gemEquipment.Option.Value;
                    option.IpAddress = ConfigurationManager.AppSettings["RemoteIP"].ToString();
                    option.Port = int.Parse(ConfigurationManager.AppSettings["RemotePort"].ToString());
                    option.DeviceId = ushort.Parse(ConfigurationManager.AppSettings["RemoteDeviceID"].ToString());
                    Logger.Info($"   - 目标地址: {option.IpAddress}:{option.Port}");
                    Logger.Info($"   - 设备ID: {option.DeviceId}");
                    Logger.Info($"   - 连接模式: {(option.IsActive ? "主动连接" : "被动等待")}");
                    Logger.Info($"   - Socket缓冲区: {option.SocketReceiveBufferSize}字节");
                    Logger.Info($"   - T3超时: {option.T3}ms");
                    Logger.Info($"   - T5超时: {option.T5}ms");
                }

                Logger.Info("⏳ 正在调用ConnectAsync...");
                var startTime = DateTime.Now;

                await _gemEquipment.ConnectAsync();

                var endTime = DateTime.Now;
                var duration = endTime - startTime;
                Logger.Info($"✅ ConnectAsync调用完成，耗时: {duration.TotalMilliseconds:F2}ms");
                Logger.Info($"🔗 当前连接状态: {(_gemEquipment.IsConnected ? "已连接" : "未连接")}");
            }
            catch (Exception ex)
            {
                Logger.Error($"❌ 连接GEM设备时发生异常: {ex.Message}");
                Logger.Error($"❌ 异常类型: {ex.GetType().Name}");
                Logger.Error($"❌ 异常堆栈: {ex.StackTrace}");
            }
        }
        #endregion

        #region 断开连接
        public void DisconnectAsync()
        {
            if (_gemEquipment == null)
            {
                Logger.Error("❌ GEM设备未初始化，无法断开连接");
                return;
            }

            try
            {
                Logger.Info("🔌 开始断开GEM设备连接...");
                Logger.Info($"🔗 当前连接状态: {(_gemEquipment.IsConnected ? "已连接" : "未连接")}");

                if (!_gemEquipment.IsConnected)
                {
                    Logger.Warning("⚠️ 设备当前未连接，无需断开");
                    return;
                }

                Logger.Info("⏳ 正在调用Disconnect...");
                var startTime = DateTime.Now;

                _gemEquipment.Disconnect();

                var endTime = DateTime.Now;
                var duration = endTime - startTime;
                Logger.Info($"✅ Disconnect调用完成，耗时: {duration.TotalMilliseconds:F2}ms");
                Logger.Info($"🔗 断开后连接状态: {(_gemEquipment.IsConnected ? "仍连接" : "已断开")}");
            }
            catch (Exception ex)
            {
                Logger.Error($"❌ 断开GEM设备连接时发生异常: {ex.Message}");
                Logger.Error($"❌ 异常类型: {ex.GetType().Name}");
                Logger.Error($"❌ 异常堆栈: {ex.StackTrace}");
            }
        }
        #endregion

        #region 发送消息
        public async Task<SecsMessage?> SendMessage(SecsMessage message)
        {
            if (_gemEquipment == null)
            {
                Logger.Error("❌ GEM设备未初始化，无法发送消息");
                return null;
            }
            if (!_gemEquipment.IsConnected)
            {
                Logger.Error("❌ GEM设备未连接，无法发送消息");
                return null;
            }

            try
            {
                var messageId = Guid.NewGuid().ToString("N")[..8]; // 生成8位消息ID用于跟踪
                var startTimestamp = DateTime.Now;

                // 记录发送开始的详细信息
                Logger.Info($"🚀 [{messageId}] 开始发送SECS消息 - S{message.S}F{message.F} | 时间: {startTimestamp:yyyy-MM-dd HH:mm:ss.fff}");
                Logger.Info($"📋 [{messageId}] 消息基本信息:");
                Logger.Info($"   - Stream: {message.S}");
                Logger.Info($"   - Function: {message.F}");
                Logger.Info($"   - ReplyExpected: {message.ReplyExpected}");
                Logger.Info($"   - Name: {message.Name ?? "未命名"}");
                Logger.Info($"   - 消息ID: {messageId}");

                // 输出连接状态
                Logger.Info($"🔗 [{messageId}] 当前连接状态: {(_gemEquipment.IsConnected ? "已连接" : "未连接")}");

                // 输出SML语言结构
                var smlStructure = FormatMessageToSML(message);
                Logger.Info($"📝 [{messageId}] SML语言结构:");
                foreach (var line in smlStructure.Split('\n'))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        Logger.Info($"   {line}");
                    }
                }

                // 输出原始消息字符串表示
                Logger.Debug($"📤 [{messageId}] 原始消息对象: {message}");

                // 输出消息的详细数据内容（发送前）
                if (message.SecsItem != null)
                {
                    Logger.Info($"📊 [{messageId}] 发送消息详细数据:");
                    var sendDetailedData = FormatSecsItemDetailed(message.SecsItem, 0);
                    foreach (var line in sendDetailedData.Split('\n'))
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            Logger.Info($"   {line}");
                        }
                    }
                }
                else
                {
                    Logger.Info($"📭 [{messageId}] 发送消息无数据项");
                }

                // 发送消息
                Logger.Info($"⏳ [{messageId}] 正在调用SendAsync发送消息...");
                var startTime = DateTime.Now;
                var ret = await _gemEquipment.SendAsync(message);
                var endTime = DateTime.Now;
                var duration = endTime - startTime;

                // 记录发送完成和返回值的详细信息
                var endTimestamp = DateTime.Now;
                Logger.Info($"✅ [{messageId}] SendAsync调用完成 | 耗时: {duration.TotalMilliseconds:F2}ms | 完成时间: {endTimestamp:yyyy-MM-dd HH:mm:ss.fff}");

                if (ret != null)
                {
                    Logger.Info($"📨 [{messageId}] 收到回复消息 - S{ret.S}F{ret.F}");
                    Logger.Info($"📋 [{messageId}] 回复消息详细信息:");
                    Logger.Info($"   - Stream: {ret.S}");
                    Logger.Info($"   - Function: {ret.F}");
                    Logger.Info($"   - Name: {ret.Name ?? "未命名"}");
                    Logger.Info($"   - 数据项数量: {(ret.SecsItem?.Count ?? 0)}");
                    Logger.Info($"   - 消息类型: {ret.GetType().Name}");

                    // 输出回复消息的SML结构
                    var replySmlStructure = FormatMessageToSML(ret);
                    Logger.Info($"📝 [{messageId}] 回复消息SML结构:");
                    foreach (var line in replySmlStructure.Split('\n'))
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            Logger.Info($"   {line}");
                        }
                    }

                    // 输出回复消息的详细数据内容
                    if (ret.SecsItem != null)
                    {
                        Logger.Info($"🔍 [{messageId}] 回复消息详细数据内容:");
                        var detailedData = FormatSecsItemDetailed(ret.SecsItem, 0);
                        foreach (var line in detailedData.Split('\n'))
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                Logger.Info($"   {line}");
                            }
                        }

                        // 额外输出原始数据的字符串表示
                        Logger.Debug($"🔍 [{messageId}] 回复消息原始数据: {ret.SecsItem}");
                    }
                    else
                    {
                        Logger.Info($"📭 [{messageId}] 回复消息无数据项");
                    }

                    // 输出回复消息的完整字符串表示
                    Logger.Debug($"📨 [{messageId}] 回复消息完整对象: {ret}");
                }
                else
                {
                    Logger.Warning($"⚠️ [{messageId}] SendAsync返回null，可能是无回复消息或发送失败");
                    Logger.Warning($"⚠️ [{messageId}] 请检查:");
                    Logger.Warning($"   - 设备连接状态: {(_gemEquipment.IsConnected ? "已连接" : "未连接")}");
                    Logger.Warning($"   - 消息是否需要回复: {message.ReplyExpected}");
                    Logger.Warning($"   - 网络连接是否正常");
                }

                var totalDuration = endTimestamp - startTimestamp;
                Logger.Info($"🏁 [{messageId}] 消息发送流程完成 | 总耗时: {totalDuration.TotalMilliseconds:F2}ms");

                // 输出性能统计
                Logger.Debug($"📊 [{messageId}] 性能统计:");
                Logger.Debug($"   - SendAsync耗时: {duration.TotalMilliseconds:F2}ms");
                Logger.Debug($"   - 总处理耗时: {totalDuration.TotalMilliseconds:F2}ms");
                Logger.Debug($"   - 开始时间: {startTimestamp:HH:mm:ss.fff}");
                Logger.Debug($"   - 结束时间: {endTimestamp:HH:mm:ss.fff}");

                return ret;
            }
            catch (Exception ex)
            {
                var errorTimestamp = DateTime.Now;
                var messageId = "ERROR"; // 如果在try块外发生异常，使用默认ID

                Logger.Error($"❌ [{messageId}] 发送SECS消息时发生异常 | 时间: {errorTimestamp:yyyy-MM-dd HH:mm:ss.fff}");
                Logger.Error($"❌ [{messageId}] 异常详细信息:");
                Logger.Error($"   - 异常类型: {ex.GetType().Name}");
                Logger.Error($"   - 异常消息: {ex.Message}");
                Logger.Error($"   - 消息信息: S{message?.S}F{message?.F}");
                Logger.Error($"   - 连接状态: {(_gemEquipment?.IsConnected ?? false ? "已连接" : "未连接")}");

                if (ex.InnerException != null)
                {
                    Logger.Error($"   - 内部异常: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                }

                Logger.Error($"❌ [{messageId}] 异常堆栈跟踪:");
                if (!string.IsNullOrEmpty(ex.StackTrace))
                {
                    foreach (var line in ex.StackTrace.Split('\n'))
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            Logger.Error($"   {line.Trim()}");
                        }
                    }
                }

                // 输出调试信息帮助排查问题
                Logger.Error($"🔍 [{messageId}] 调试信息:");
                Logger.Error($"   - GEM设备是否为null: {(_gemEquipment == null ? "是" : "否")}");
                Logger.Error($"   - 消息是否为null: {(message == null ? "是" : "否")}");

                if (_gemEquipment != null)
                {
                    try
                    {
                        Logger.Error($"   - 设备类型: {_gemEquipment.GetType().FullName}");
                        Logger.Error($"   - 设备MDLN: {_gemEquipment.MDLN ?? "未设置"}");
                    }
                    catch (Exception deviceEx)
                    {
                        Logger.Error($"   - 获取设备信息时异常: {deviceEx.Message}");
                    }
                }

                return null;
            }
        }
        #endregion

        #region 判断是否连接上主机
        public bool IsConnected()
        {
            try
            {
                var isConnected = _gemEquipment?.IsConnected ?? false;
                //Logger.Debug($"🔍 查询连接状态: {(isConnected ? "已连接" : "未连接")}");
                return isConnected;
            }
            catch (Exception ex)
            {
                Logger.Error($"❌ 查询连接状态时发生异常: {ex.Message}");
                return false;
            }
        }
        #endregion

        #region 辅助方法
        /// <summary>
        /// 将SECS消息格式化为SML语言结构
        /// </summary>
        /// <param name="message">SECS消息</param>
        /// <returns>SML格式字符串</returns>
        private string FormatMessageToSML(SecsMessage message)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine($"S{message.S}F{message.F}");

                if (message.SecsItem != null)
                {
                    sb.AppendLine(FormatSecsItemToSML(message.SecsItem, 0));
                }
                else
                {
                    sb.AppendLine("  <无数据项>");
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                Logger.Error($"格式化SML时发生错误: {ex.Message}");
                return $"S{message.S}F{message.F} <格式化错误: {ex.Message}>";
            }
        }

        /// <summary>
        /// 将SECS数据项格式化为SML格式
        /// </summary>
        /// <param name="item">SECS数据项</param>
        /// <param name="indent">缩进级别</param>
        /// <returns>SML格式字符串</returns>
        private string FormatSecsItemToSML(Item item, int indent)
        {
            try
            {
                var indentStr = new string(' ', indent * 2);
                var sb = new StringBuilder();

                switch (item.Format)
                {
                    case SecsFormat.List:
                        sb.AppendLine($"{indentStr}<L[{item.Count}]");
                        for (int i = 0; i < item.Count; i++)
                        {
                            var subItem = item[i];
                            sb.Append(FormatSecsItemToSML(subItem, indent + 1));
                        }
                        sb.AppendLine($"{indentStr}>");
                        break;

                    case SecsFormat.ASCII:
                        sb.AppendLine($"{indentStr}<A[{item.Count}] \"{item}\">");
                        break;

                    case SecsFormat.U1:
                        sb.AppendLine($"{indentStr}<U1[{item.Count}] {item}>");
                        break;

                    case SecsFormat.U2:
                        sb.AppendLine($"{indentStr}<U2[{item.Count}] {item}>");
                        break;

                    case SecsFormat.U4:
                        sb.AppendLine($"{indentStr}<U4[{item.Count}] {item}>");
                        break;

                    case SecsFormat.U8:
                        sb.AppendLine($"{indentStr}<U8[{item.Count}] {item}>");
                        break;

                    case SecsFormat.I1:
                        sb.AppendLine($"{indentStr}<I1[{item.Count}] {item}>");
                        break;

                    case SecsFormat.I2:
                        sb.AppendLine($"{indentStr}<I2[{item.Count}] {item}>");
                        break;

                    case SecsFormat.I4:
                        sb.AppendLine($"{indentStr}<I4[{item.Count}] {item}>");
                        break;

                    case SecsFormat.I8:
                        sb.AppendLine($"{indentStr}<I8[{item.Count}] {item}>");
                        break;

                    case SecsFormat.F4:
                        sb.AppendLine($"{indentStr}<F4[{item.Count}] {item}>");
                        break;

                    case SecsFormat.F8:
                        sb.AppendLine($"{indentStr}<F8[{item.Count}] {item}>");
                        break;

                    case SecsFormat.Boolean:
                        sb.AppendLine($"{indentStr}<BOOLEAN[{item.Count}] {item}>");
                        break;

                    case SecsFormat.Binary:
                        sb.AppendLine($"{indentStr}<B[{item.Count}] {FormatBinaryData(item)}>");
                        break;

                    default:
                        sb.AppendLine($"{indentStr}<{item.Format}[{item.Count}] {item}>");
                        break;
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                Logger.Error($"格式化SECS数据项时发生错误: {ex.Message}");
                return $"{new string(' ', indent * 2)}<格式化错误: {ex.Message}>\n";
            }
        }

        /// <summary>
        /// 格式化二进制数据
        /// </summary>
        /// <param name="item">二进制数据项</param>
        /// <returns>格式化后的字符串</returns>
        private string FormatBinaryData(Item item)
        {
            try
            {
                // 这里可以根据需要格式化二进制数据
                // 例如显示为十六进制
                return $"0x{item}";
            }
            catch
            {
                return "Binary Data";
            }
        }

        /// <summary>
        /// 格式化SECS数据项的详细内容
        /// </summary>
        /// <param name="item">SECS数据项</param>
        /// <param name="indent">缩进级别</param>
        /// <returns>详细格式字符串</returns>
        private string FormatSecsItemDetailed(Item item, int indent)
        {
            try
            {
                var indentStr = new string(' ', indent * 2);
                var sb = new StringBuilder();

                sb.AppendLine($"{indentStr}[{item.Format}] Count={item.Count}");

                if (item.Format == SecsFormat.List)
                {
                    for (int i = 0; i < item.Count; i++)
                    {
                        sb.AppendLine($"{indentStr}  [{i}]:");
                        sb.Append(FormatSecsItemDetailed(item[i], indent + 2));
                    }
                }
                else
                {
                    sb.AppendLine($"{indentStr}  Value: {item}");
                    sb.AppendLine($"{indentStr}  Type: {item.GetType().Name}");
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                Logger.Error($"格式化详细数据时发生错误: {ex.Message}");
                return $"{new string(' ', indent * 2)}详细数据格式化错误: {ex.Message}\n";
            }
        }
        #endregion

        #region 连接状态处理
        private void OnConnectionChanged(object? sender, ConnectionState state)
        {
            string stateDescription = state switch
            {
                ConnectionState.Connecting => "连接中 (Connecting)",
                ConnectionState.Connected => "已连接 (Connected) - TCP连接已建立，等待SECS握手",
                ConnectionState.Selected => "已选择 (Selected) - SECS协议握手完成，可以发送消息",
                _ => $"未知状态 ({state})"
            };

            Logger.Info($"🔄 连接状态变化: {stateDescription}");

            if (state == ConnectionState.Selected)
            {
                Logger.Info("✅ 设备已准备好，可以发送SECS消息");
            }
            else if (state == ConnectionState.Connected)
            {
                Logger.Warning("⚠️ TCP连接已建立，正在进行SECS协议握手...");
            }
            else if (state == ConnectionState.Connecting)
            {
                Logger.Info("🔌 正在建立连接...");
            }
        }
        #endregion
    }
}
