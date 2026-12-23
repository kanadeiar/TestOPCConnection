using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;

namespace WpfApp;

public class SimpleOpcClientService
{
    Func<CancellationToken, Task<ManagedSession>> _sessionFactory;
    ManagedSession? _session;

    public SimpleOpcClientService(IServiceProvider provider)
    {
        _sessionFactory = provider.GetRequiredService<Func<CancellationToken, Task<ManagedSession>>>();
    }

    public async Task<ManagedSession> StartAsync(CancellationToken ct)
    {
        _session = await _sessionFactory(ct);
        return _session;
    }

    public async Task<DataValue> CurrentStateOfStartReadAsync()
    {
        if (_session == null) return DataValue.Null;

        var node = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Start");
        return await _session.ReadValueAsync(node);
    }

    public async Task<DataValue> WorkReadAsync()
    {
        if (_session == null) return DataValue.Null;

        var node = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Work");
        return await _session.ReadValueAsync(node);
    }

    public async Task<bool> CommandStartAsync(CancellationToken ct)
    {
        if (_session == null) return false;

        var writeValue = new WriteValue
        {
            NodeId = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Start"),
            AttributeId = Attributes.Value,
            Value = new DataValue(new Variant(true)),
        };
        var writeResponse = await _session.WriteAsync(null, new[] { writeValue }, ct);
        
        Console.WriteLine($"Результат записи старта: {writeResponse.Results[0]}");
        return writeResponse.Results.Contains(x => StatusCode.IsGood(x.Code));
    }

    public async Task<bool> CommandStopAsync(CancellationToken ct)
    {
        if (_session == null) return false;

        var writeValue = new WriteValue
        {
            NodeId = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Stop"),
            AttributeId = Attributes.Value,
            Value = new DataValue(new Variant(true)),
        };
        var writeResponse = await _session.WriteAsync(null, new[] { writeValue }, ct);

        return writeResponse.Results.Contains(x => StatusCode.IsGood(x.Code));
    }
}
