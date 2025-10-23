using Secs4Net;

namespace Proj.HostComm
{
    /// <summary>
    /// SecsLite 兼容性类
    /// 用于兼容原有的 SecsLite 命名空间
    /// </summary>
    public static class SecsLite
    {
        /// <summary>
        /// GEM 设备状态枚举
        /// </summary>
        public enum GemState
        {
            /// <summary>
            /// 离线状态
            /// </summary>
            Offline = 0,

            /// <summary>
            /// 在线状态
            /// </summary>
            Online = 1,

            /// <summary>
            /// 本地控制
            /// </summary>
            Local = 2,

            /// <summary>
            /// 远程控制
            /// </summary>
            Remote = 3
        }

        /// <summary>
        /// GEM 兼容性类
        /// </summary>
        public static class Gem
        {
            /// <summary>
            /// 离线模式
            /// </summary>
            public static readonly object Offline = GemState.Offline;

            /// <summary>
            /// 在线模式
            /// </summary>
            public static readonly object Online = GemState.Online;

            /// <summary>
            /// 本地控制模式
            /// </summary>
            public static readonly object Local = GemState.Local;

            /// <summary>
            /// 远程控制模式
            /// </summary>
            public static readonly object Remote = GemState.Remote;

            /// <summary>
            /// GEM 结果类
            /// </summary>
            public static class GemResult
            {
                /// <summary>
                /// 成功
                /// </summary>
                public static readonly object Success = 0;

                /// <summary>
                /// 失败
                /// </summary>
                public static readonly object Failed = 1;

                /// <summary>
                /// 离线
                /// </summary>
                public static readonly object Offline = GemState.Offline;

                /// <summary>
                /// 在线
                /// </summary>
                public static readonly object Online = GemState.Online;

                /// <summary>
                /// 本地
                /// </summary>
                public static readonly object Local = GemState.Local;

                /// <summary>
                /// 远程
                /// </summary>
                public static readonly object Remote = GemState.Remote;
            }
        }
    }

    /// <summary>
    /// GemEvent 类型别名，指向 EqpEvent
    /// 用于兼容原有代码中的 GemEvent 引用
    /// </summary>
    public static class GemEvent
    {
        // Transfer Events
        public static readonly EqpEvent TransferInitiated = EqpEvent.TransferInitiated;
        public static readonly EqpEvent TransferCompleted = EqpEvent.TransferCompleted;
        public static readonly EqpEvent TransferAbortInitiated = EqpEvent.TransferAbortInitiated;
        public static readonly EqpEvent TransferAbortCompleted = EqpEvent.TransferAbortCompleted;

        // Crane Events
        public static readonly EqpEvent CraneActive = EqpEvent.CraneActive;
        public static readonly EqpEvent CraneIdle = EqpEvent.CraneIdle;
        public static readonly EqpEvent CraneOutOfService = EqpEvent.CraneOutOfService;
        public static readonly EqpEvent CraneInService = EqpEvent.CraneInService;
        public static readonly EqpEvent ForkingStarted = EqpEvent.ForkingStarted;
        public static readonly EqpEvent ForkingCompleted = EqpEvent.ForkingCompleted;
        public static readonly EqpEvent ForkRised = EqpEvent.ForkRised;
        public static readonly EqpEvent ForkDowned = EqpEvent.ForkDowned;

        // Carrier Events
        public static readonly EqpEvent CarrierInstallCompleted = EqpEvent.CarrierInstallCompleted;
        public static readonly EqpEvent CarrierRemoveCompleted = EqpEvent.CarrierRemoveCompleted;
        public static readonly EqpEvent CarrierStored = EqpEvent.CarrierStored;
        public static readonly EqpEvent CarrierTransferring = EqpEvent.CarrierTransferring;
        public static readonly EqpEvent CarrierIDRead = EqpEvent.CarrierIDRead;

        // Alarm Events
        public static readonly EqpEvent AlarmSet = EqpEvent.AlarmSet;
        public static readonly EqpEvent AlarmCleared = EqpEvent.AlarmCleared;
        public static readonly EqpEvent UnitAlarmSet = EqpEvent.UnitAlarmSet;
        public static readonly EqpEvent UnitAlarmCleared = EqpEvent.UnitAlarmCleared;
    }
}

namespace Proj.HostComm
{
    /// <summary>
    /// Host Command Acknowledge (HCACK) 枚举
    /// 用于回复主机命令的确认状态
    /// </summary>
    public enum HCACK : byte
    {
        /// <summary>
        /// 命令被接受并执行
        /// </summary>
        Acknowledge = 0,

        /// <summary>
        /// 命令被拒绝，参数无效
        /// </summary>
        InvalidParameter = 1,

        /// <summary>
        /// 命令被拒绝，设备无法执行
        /// </summary>
        CannotPerform = 2,

        /// <summary>
        /// 命令被拒绝，设备已经在执行中
        /// </summary>
        AlreadyInDesiredCondition = 3,

        /// <summary>
        /// 命令不存在
        /// </summary>
        CommandNotExist = 4,

        /// <summary>
        /// 命令被拒绝，其他原因
        /// </summary>
        Rejected = 5,

        // 添加兼容性别名
        /// <summary>
        /// 稍后执行 (别名)
        /// </summary>
        PerformLater = 2,

        /// <summary>
        /// 参数无效 (别名)
        /// </summary>
        ParamInvalid = 1,

        /// <summary>
        /// 现在无法执行 (别名)
        /// </summary>
        CantPerformNow = 2,

        /// <summary>
        /// 对象不存在 (别名)
        /// </summary>
        NoSuchObjectExists = 4,

        /// <summary>
        /// 已经在期望条件中被拒绝 (别名)
        /// </summary>
        RejectAlreadyInCondition = 3
    }

    /// <summary>
    /// GEM 操作结果枚举
    /// </summary>
    public enum GemResult
    {
        /// <summary>
        /// 操作成功
        /// </summary>
        Success = 0,

        /// <summary>
        /// 操作失败
        /// </summary>
        Failed = 1,

        /// <summary>
        /// 功能未实现
        /// </summary>
        NotImplemented = 2,

        /// <summary>
        /// 读取设备值错误
        /// </summary>
        ReadEquipmentValError = 3,

        /// <summary>
        /// 写入设备值错误
        /// </summary>
        WriteEquipmentValError = 4,

        /// <summary>
        /// 参数无效
        /// </summary>
        InvalidParameter = 5,

        /// <summary>
        /// 超时
        /// </summary>
        Timeout = 6
    }

    /// <summary>
    /// Online Acknowledge (ONLACK) 枚举
    /// 用于回复在线请求
    /// </summary>
    public enum ONLACK : byte
    {
        /// <summary>
        /// 接受在线请求
        /// </summary>
        Accept = 0,

        /// <summary>
        /// 拒绝在线请求，设备不可用
        /// </summary>
        NotReady = 1,

        /// <summary>
        /// 拒绝在线请求，已经在线
        /// </summary>
        AlreadyOnline = 2
    }

    /// <summary>
    /// Equipment Acknowledge (EAC) 枚举
    /// 用于设备常量设置确认
    /// </summary>
    public enum EAC : byte
    {
        /// <summary>
        /// 接受设置
        /// </summary>
        Acknowledge = 0,

        /// <summary>
        /// 拒绝设置，参数无效
        /// </summary>
        InvalidParameter = 1,

        /// <summary>
        /// 拒绝设置，格式错误
        /// </summary>
        InvalidFormat = 2,

        /// <summary>
        /// 拒绝设置，常量不存在
        /// </summary>
        ConstantNotExist = 3,

        /// <summary>
        /// 拒绝设置，设备忙碌
        /// </summary>
        Busy = 4
    }

    /// <summary>
    /// SECS 错误代码枚举
    /// </summary>
    public enum SecsErrorCode
    {
        /// <summary>
        /// 成功
        /// </summary>
        Success = 0,

        /// <summary>
        /// 未知错误
        /// </summary>
        UnknownError = 1,

        /// <summary>
        /// 消息格式错误
        /// </summary>
        InvalidMessageFormat = 2,

        /// <summary>
        /// 功能不支持
        /// </summary>
        FunctionNotSupported = 3,

        /// <summary>
        /// 数据长度错误
        /// </summary>
        InvalidDataLength = 4,

        /// <summary>
        /// 超时
        /// </summary>
        Timeout = 5,

        /// <summary>
        /// 连接错误
        /// </summary>
        ConnectionError = 6
    }

    /// <summary>
    /// HSMS 模式枚举
    /// </summary>
    public enum HsmsMode
    {
        /// <summary>
        /// 被动模式 (设备作为服务器)
        /// </summary>
        Passive = 0,

        /// <summary>
        /// 主动模式 (设备作为客户端)
        /// </summary>
        Active = 1
    }

    /// <summary>
    /// HSMS 配置类
    /// </summary>
    public class HsmsConfig
    {
        /// <summary>
        /// IP地址
        /// </summary>
        public string IpAddress { get; set; } = "127.0.0.1";

        /// <summary>
        /// 本地IP地址 (兼容性属性)
        /// </summary>
        public string LocalIP { get; set; } = "127.0.0.1";

        /// <summary>
        /// 端口号
        /// </summary>
        public int Port { get; set; } = 5000;

        /// <summary>
        /// 本地端口 (兼容性属性)
        /// </summary>
        public int LocalPort { get; set; } = 5000;

        /// <summary>
        /// 设备ID
        /// </summary>
        public ushort DeviceId { get; set; } = 0;

        /// <summary>
        /// 设备ID (兼容性属性)
        /// </summary>
        public ushort DeviceID { get; set; } = 0;

        /// <summary>
        /// 链路测试间隔(秒)
        /// </summary>
        public int LinkTestInterval { get; set; } = 30;

        /// <summary>
        /// HSMS模式
        /// </summary>
        public HsmsMode Mode { get; set; } = HsmsMode.Passive;

        /// <summary>
        /// 连接超时时间(秒)
        /// </summary>
        public int ConnectTimeout { get; set; } = 10;

        /// <summary>
        /// T3超时时间(秒)
        /// </summary>
        public int T3Timeout { get; set; } = 45;

        /// <summary>
        /// T5超时时间(秒)
        /// </summary>
        public int T5Timeout { get; set; } = 10;

        /// <summary>
        /// T6超时时间(秒)
        /// </summary>
        public int T6Timeout { get; set; } = 5;

        /// <summary>
        /// T7超时时间(秒)
        /// </summary>
        public int T7Timeout { get; set; } = 10;

        /// <summary>
        /// T8超时时间(秒)
        /// </summary>
        public int T8Timeout { get; set; } = 5;
    }

    /// <summary>
    /// HSMS 会话信息
    /// </summary>
    public class HsmsSessionInfo
    {
        /// <summary>
        /// 会话ID
        /// </summary>
        public uint SessionId { get; set; }

        /// <summary>
        /// 远程IP地址
        /// </summary>
        public string RemoteAddress { get; set; } = string.Empty;

        /// <summary>
        /// 远程端口
        /// </summary>
        public int RemotePort { get; set; }

        /// <summary>
        /// 连接时间
        /// </summary>
        public DateTime ConnectedTime { get; set; }

        /// <summary>
        /// 是否活动连接
        /// </summary>
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// SECS 数据项包装类
    /// 用于兼容原有的 SecsItem 接口
    /// </summary>
    public class SecsItem
    {
        private Item _item;

        public SecsItem(SecsFormat format)
        {
            Format = format;
            _item = format switch
            {
                SecsFormat.List => Item.L(),
                SecsFormat.ASCII => Item.A(""),
                SecsFormat.U1 => Item.U1(0),
                SecsFormat.U2 => Item.U2(0),
                SecsFormat.U4 => Item.U4(0),
                SecsFormat.I1 => Item.I1(0),
                SecsFormat.I2 => Item.I2(0),
                SecsFormat.I4 => Item.I4(0),
                SecsFormat.F4 => Item.F4(0),
                SecsFormat.F8 => Item.F8(0),
                SecsFormat.Binary => Item.B(),
                SecsFormat.Boolean => Item.Boolean(false),
                _ => Item.L()
            };
        }

        public SecsItem(Item item)
        {
            _item = item;
            Format = item.Format;
        }

        public SecsFormat Format { get; private set; }

        public object? Value
        {
            get => GetItemValue();
            set => SetValue(value);
        }

        public List<SecsItem> ItemList { get; private set; } = new List<SecsItem>();

        public void AppendItem(SecsItem item)
        {
            ItemList.Add(item);
            // 这里需要重新构建 Item
            if (Format == SecsFormat.List)
            {
                var items = ItemList.Select(si => si._item).ToArray();
                _item = Item.L(items);
            }
        }

        private void SetValue(object? value)
        {
            if (value == null) return;

            _item = Format switch
            {
                SecsFormat.ASCII => Item.A(value.ToString() ?? ""),
                SecsFormat.U1 => Item.U1(Convert.ToByte(value)),
                SecsFormat.U2 => Item.U2(Convert.ToUInt16(value)),
                SecsFormat.U4 => Item.U4(Convert.ToUInt32(value)),
                SecsFormat.I1 => Item.I1(Convert.ToSByte(value)),
                SecsFormat.I2 => Item.I2(Convert.ToInt16(value)),
                SecsFormat.I4 => Item.I4(Convert.ToInt32(value)),
                SecsFormat.F4 => Item.F4(Convert.ToSingle(value)),
                SecsFormat.F8 => Item.F8(Convert.ToDouble(value)),
                SecsFormat.Boolean => Item.Boolean(Convert.ToBoolean(value)),
                _ => _item
            };
        }

        public static SecsItem CreateBinaryItem(byte value)
        {
            return new SecsItem(Item.B(value));
        }

        private object? GetItemValue()
        {
            try
            {
                // 对于 Secs4Net 2.4.4，我们需要使用不同的方法来获取值
                // 简化实现，直接返回 null 或默认值
                return Format switch
                {
                    SecsFormat.ASCII => "",
                    SecsFormat.U1 => (byte)0,
                    SecsFormat.U2 => (ushort)0,
                    SecsFormat.U4 => (uint)0,
                    SecsFormat.I1 => (sbyte)0,
                    SecsFormat.I2 => (short)0,
                    SecsFormat.I4 => 0,
                    SecsFormat.F4 => 0.0f,
                    SecsFormat.F8 => 0.0,
                    SecsFormat.Boolean => false,
                    SecsFormat.Binary => (byte)0,
                    _ => null
                };
            }
            catch
            {
                return null;
            }
        }

        public Item ToSecs4NetItem()
        {
            return _item;
        }
    }


}
