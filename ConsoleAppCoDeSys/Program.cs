using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;

Console.WriteLine("Опытное приложение связи с OPC-сервером CoDeSys v3");

var ct = CancellationToken.None;
var endpointUrl = "opc.tcp://localhost:4840"; // IP адрес получен с помощью Keekware OPC Server - путем настройки подключеия к OPA UA Серверу CoDeSys v3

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
using var session = await sessionFactory(ct);

Console.WriteLine($"Подключено к серверу. ID сессии: {session.SessionId}");

// 3. Чтение значения узла (например, текущее время сервера: i=2258)
var nodeId = new NodeId(2258, 0); // ns=0;i=2258 (Server_ServerStatus_CurrentTime)
var value = await session.ReadValueAsync(nodeId);
Console.WriteLine($"Текущее время сервера: {value.WrappedValue} (Статус: {value.StatusCode})");

// 4. Чтение значения произвольного узла
var n1 = NodeId.Parse("ns=4;s=|var|CODESYS Control Win V3.Application.GVL.DO_LampWork");
var value1 = await session.ReadValueAsync(n1);
Console.WriteLine($"Текущее значение DO_LampWork: {value1.WrappedValue} (Статус: {value1.StatusCode})");

Console.WriteLine("Нажать для продолжения");
Console.ReadKey();

// 4. Чтение значения произвольного узла
var n2 = NodeId.Parse("ns=4;s=|var|CODESYS Control Win V3.Application.GVL.DO_ComMotor");
var value2 = await session.ReadValueAsync(n2);
Console.WriteLine($"Текущее значение DO_ComMotor: {value1.WrappedValue} (Статус: {value1.StatusCode})");


Console.WriteLine("Нажмите любую кнопку ...");
Console.ReadKey();
