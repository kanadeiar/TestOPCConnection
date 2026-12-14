using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;

Console.WriteLine("Опытное приложение связи с OPC-сервером");

var ct = CancellationToken.None;
string endpointUrl = "opc.tcp://127.0.0.1:49320";

// 1. Настройка сервисов и конфигурации клиента
var services = new ServiceCollection();

services
    .AddOpcUa()
    .AddClient(opt =>
    {
        opt.ApplicationName = "MyOpcUaClient";
        opt.ApplicationUri = "urn:localhost:MyOpcUaClient";
        opt.ProductUri = "uri:example.com:MyOpcUaClient";

        // Настройка управляемой сессии
        opt.Session = new ManagedSessionOptions
        {
            Endpoint = new ConfiguredEndpoint(null, new EndpointDescription(endpointUrl)),
            // Для тестов без проверки сертификатов (в продакшене отключить)
        };
    });

await using var provider = services.BuildServiceProvider();

// 2. Получение фабрики сессий и подключение
var sessionFactory = provider.GetRequiredService<Func<CancellationToken, Task<ManagedSession>>>();
using ManagedSession session = await sessionFactory(ct);

Console.WriteLine($"Подключено к серверу. ID сессии: {session.SessionId}");

// 3. Чтение значения узла (например, текущее время сервера: i=2258)
NodeId nodeId = new NodeId(2258, 0); // ns=0;i=2258 (Server_ServerStatus_CurrentTime)
DataValue value = await session.ReadValueAsync(nodeId);
Console.WriteLine($"Текущее время сервера: {value.WrappedValue} (Статус: {value.StatusCode})");

// 4. Чтение значения произвольного узла
var n1 = NodeId.Parse("ns=2;s=ChannelMitsubishiFX.DeviceFX3U.MetrazhSutki");
var value1 = await session.ReadValueAsync(n1);
Console.WriteLine($"Текущее значение MetrazhSutki: {value1.WrappedValue} (Статус: {value1.StatusCode})");

var updated = value1.WrappedValue.GetUInt32() + 1;

// 5. Запись значения в узел (пример для пользовательского тега)
var writeValue = new WriteValue
{
    NodeId = NodeId.Parse("ns=2;s=ChannelMitsubishiFX.DeviceFX3U.MetrazhSutki"),
    AttributeId = Attributes.Value,
    Value = new DataValue(new Variant((uint)updated)),
};
WriteResponse writeResponse = await session.WriteAsync(null, new[] { writeValue }, ct);
Console.WriteLine($"Результат записи: {writeResponse.Results[0]}");

// 6. Чтение нового значения произвольного узла
var n2 = NodeId.Parse("ns=2;s=ChannelMitsubishiFX.DeviceFX3U.MetrazhSutki");
var value2 = await session.ReadValueAsync(n2);
Console.WriteLine($"Новое значение MetrazhSutki: {value2.WrappedValue} (Статус: {value2.StatusCode})");

Console.WriteLine("Нажмите любую кнопку ...");
Console.ReadKey();
