using Secs4Net;
using SemiLib;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

public sealed class SemiGemClient : IDisposable
{
    private readonly SecsGem _client;
    private readonly CancellationTokenSource _cts = new();

    public event EventHandler<SecsMessage>? MessageReceived;          // 传统 SECS
    //public event EventHandler<GEMMessage>? GemMessageReceived;        // GEM 专属
    
    public SemiGemClient(DeviceConfig cfg)
    {
        var ep = new Endpoint(IPAddress.Parse(cfg.Host), cfg.Port);
        _client = new SecsGem(ep);

        // 传统 SECS 事件
        _client.MessageReceived += (s, msg) => MessageReceived?.Invoke(this, msg);

        // GEM 事件（如 S2F3、S2F4 等）
        _client.GEMMessageReceived += (s, gemMsg) => GemMessageReceived?.Invoke(this, gemMsg);
    }

    public async Task ConnectAsync() =>
        await _client.ConnectAsync(_cts.Token);

    public async Task DisconnectAsync() =>
        await _client.DisconnectAsync(_cts.Token);

    // GEM 的 S1F1
    public async Task<GEMMessage?> SendS1F1Async()
    {
        var secMsg = SECSMessage.S1F1();
        var res = await _client.SendAsync(secMsg, _cts.Token);
        return res as GEMMessage; // 这里可以做类型转换或更细粒度的解析
    }

    // 下面演示 GEM 级别的 S2F3（设备信息查询）
    public async Task<GEMMessage?> SendS2F3Async()
    {
        var secMsg = SECSMessage.S2F3();
        var res = await _client.SendAsync(secMsg, _cts.Token);
        return res as GEMMessage;
    }

    public void Dispose()
    {
        _cts.Cancel();
        _client.Dispose();
    }
}
