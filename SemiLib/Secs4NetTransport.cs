using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Secs4Net;
namespace SemiLib
{
    internal sealed class Secs4NetTransport : ISecsTransport
    {
        
        private readonly SecsClient _client;
        private readonly DeviceConfig _config;

        public Secs4NetTransport(DeviceConfig config)
        {
            _config = config;
            _client = new SECSClient(
                new NetworkEndpoint(_config.IpAddress, _config.Port),
                null, // no cert for non‑TLS
                _config.UseTls
            );
        }

        public async Task ConnectAsync(CancellationToken token = default)
        {
            await _client.ConnectAsync(token);
        }

        public async Task DisconnectAsync(CancellationToken token = default)
        {
            await _client.DisconnectAsync(token);
        }

        public async Task<byte[]> SendAsync(byte[] data, CancellationToken token = default)
        {
            // secs4net 把字节数组封装成 SECS Message
            var secsMessage = SECSMessage.FromBytes(data);
            await _client.SendAsync(secsMessage, token);
            return data; // 返回原始数据，调用方自行解析
        }

        public async Task<byte[]> ReceiveAsync(CancellationToken token = default)
        {
            var secsMessage = await _client.ReceiveAsync(token);
            return secsMessage?.ToBytes() ?? Array.Empty<byte>();
        }

        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}
