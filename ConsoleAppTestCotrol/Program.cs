using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;

Console.WriteLine("Опытное приложение связи с OPC-сервером");

var ct = CancellationToken.None;
var endpointUrl = "opc.tcp://127.0.0.1:49320";

// 1. Настройка сервисов и конфигурации клиента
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

// 2. Получение фабрики сессий и подключение
var sessionFactory = provider.GetRequiredService<Func<CancellationToken, Task<ManagedSession>>>();
await using var session = await sessionFactory(ct);

Console.WriteLine($"Подключено к серверу. ID сессии: {session.SessionId}");

var n1 = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Start");
var value1 = await session.ReadValueAsync(n1);
Console.WriteLine($"Текущее значение Start: {value1.WrappedValue} (Статус: {value1.StatusCode})");


Console.WriteLine("Нажать любую кнопку для старта");
Console.ReadKey();
var writeValue = new WriteValue
{
    NodeId = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Start"),
    AttributeId = Attributes.Value,
    Value = new DataValue(new Variant(true)),
};
var writeResponse = await session.WriteAsync(null, new[] { writeValue }, ct);
Console.WriteLine($"Результат записи: {writeResponse.Results[0]}");

Console.WriteLine("Состояние:");
var nWork = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Work");
var valueWork = await session.ReadValueAsync(nWork);
Console.WriteLine($"Текущее значение Work: {valueWork.WrappedValue} (Статус: {valueWork.StatusCode})");

Console.WriteLine("Нажать любую кнопку для остановки");
Console.ReadKey();
writeValue = new WriteValue
{
    NodeId = NodeId.Parse("ns=2;s=ChannelSiemens.DeviceS7_1200.Stop"),
    AttributeId = Attributes.Value,
    Value = new DataValue(new Variant(true)),
};
writeResponse = await session.WriteAsync(null, new[] { writeValue }, ct);
Console.WriteLine($"Результат записи: {writeResponse.Results[0]}");


Console.WriteLine("Нажать любую кнопку для завершения ...");
Console.ReadKey();
