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
}
