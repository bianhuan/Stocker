using System;
using System.Threading;
using System.Threading.Tasks;

namespace SemiLib
{
    /// <summary>
    /// 与设备的底层 SECS/GEM 传输层抽象。
    /// </summary>
    public interface ISecsTransport : IDisposable
    {
        Task ConnectAsync(CancellationToken token = default);
        Task DisconnectAsync(CancellationToken token = default);
        Task<byte[]> SendAsync(byte[] data, CancellationToken token = default);
        Task<byte[]> ReceiveAsync(CancellationToken token = default);
    }
}
