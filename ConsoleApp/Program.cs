

using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;

const string endpointUrl = "opc.tcp://127.0.0.1:49320";

var services = new ServiceCollection();

services
    .AddOpcUa()
    .AddClient(opt =>
    {
        opt.ApplicationName = "MyOpcUaClient";
        opt.ApplicationUri = "urn:localhost:MyOpcUaClient";
        opt.ProductUri = "uri:example.com:MyOpcUaClient";

        opt.Session = new ManagedSessionOptions
        {
            Endpoint = new ConfiguredEndpoint(null, new EndpointDescription(endpointUrl)),
        };
    });

await using var provider = services.BuildServiceProvider();

Console.WriteLine("Простейшее приложение связи с OPC-сервером");

var ct = CancellationToken.None;
var sessionFactory = provider.GetRequiredService<Func<CancellationToken, Task<ManagedSession>>>();
await using var session = await sessionFactory(ct);

Console.WriteLine($"Подключено к серверу. ID сессии: {session.SessionId}");

var n1 = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Work");
var value1 = await session.ReadValueAsync(n1);
Console.WriteLine($"Текущее значение Work: {value1.WrappedValue} (Статус: {value1.StatusCode})");

Console.WriteLine("Нажмите любую кнопку ...");
Console.ReadKey();