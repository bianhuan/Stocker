using System;
using System.Net;

namespace SemiLib
{
    /// <summary>
    /// 连接设备的配置信息。
    /// </summary>
    public sealed class DeviceConfig
    {
        public string Name { get; init; } = "MyDevice";
        public string Host { get; init; } = "192.168.10.10";
        public int Port { get; init; } = 5000;
        public bool UseTls { get; init; } = false;
    }

}
