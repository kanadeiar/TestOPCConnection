using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ConsoleAppTestAIControl;

public class GeneralOpcClientService(IServiceProvider provider)
{
    Func<CancellationToken, Task<ManagedSession>> _sessionFactory = provider.GetRequiredService<Func<CancellationToken, Task<ManagedSession>>>();
    ManagedSession? _session;

    public async Task<ManagedSession> StartAsync(CancellationToken ct)
    {
        _session = await _sessionFactory(ct);
        return _session;
    }

    public async Task<DataValue> WorkReadAsync()
    {
        if (_session == null) return DataValue.Null;

        var node = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Work");
        return await _session.ReadValueAsync(node);
    }

    public async Task<StatusCode> CommandStartAsync(CancellationToken ct)
    {
        if (_session == null) return StatusCodes.Bad;

        var writeValue = new WriteValue
        {
            NodeId = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Start"),
            AttributeId = Attributes.Value,
            Value = new DataValue(new Variant(true)),
        };
        var writeResponse = await _session.WriteAsync(null, new[] { writeValue }, ct);

        return writeResponse.Results[0];
    }

    public async Task<StatusCode> CommandStopAsync(CancellationToken ct)
    {
        if (_session == null) return StatusCodes.Bad;

        var writeValue = new WriteValue
        {
            NodeId = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Stop"),
            AttributeId = Attributes.Value,
            Value = new DataValue(new Variant(true)),
        };
        var writeResponse = await _session.WriteAsync(null, new[] { writeValue }, ct);

        return writeResponse.Results[0];
    }

    public async Task<DataValue> SpeedReadAsync()
    {
        if (_session == null) return DataValue.Null;

        var node = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Speed");
        return await _session.ReadValueAsync(node);
    }

    public async Task<StatusCode> CommandSetSpeed(int speed, CancellationToken ct)
    {
        if (_session == null) return StatusCodes.Bad;

        var writeValue = new WriteValue
        {
            NodeId = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Speed"),
            AttributeId = Attributes.Value,
            Value = new DataValue(new Variant((uint)speed)),
        };
        var writeResponse = await _session.WriteAsync(null, new[] { writeValue }, ct);

        return writeResponse.Results[0];
    }
}
