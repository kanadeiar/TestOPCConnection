using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;
using WpfApp;

Console.WriteLine("Опытное приложение связи с OPC-сервером");

var ct = CancellationToken.None;
var endpointUrl = "opc.tcp://127.0.0.1:49320";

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
services
    .AddSingleton<SimpleOpcClientService>();

await using var provider = services.BuildServiceProvider();

var service = provider.GetRequiredService<SimpleOpcClientService>();
using var session = await service.StartAsync(ct);

Console.WriteLine($"Подключено к серверу. ID сессии: {session.SessionId}");

var start = await service.CurrentStateOfStartReadAsync();
Console.WriteLine($"Текущее значение Start: {start.WrappedValue} (Статус: {start.StatusCode})");

Console.WriteLine("Нажать любую кнопку для старта");
Console.ReadKey();

var resultStart = await service.CommandStartAsync(ct);
Console.WriteLine("Запись старта: " + resultStart);

Console.WriteLine("Состояние:");
var work = await service.WorkReadAsync();
Console.WriteLine($"Текущее значение Work: {work.WrappedValue} (Статус: {work.StatusCode})");

Console.WriteLine("Нажать любую кнопку для остановки");
Console.ReadKey();

var resultStop = await service.CommandStopAsync(ct);
Console.WriteLine("Запись остановки: " + resultStart);

Console.WriteLine("Нажать любую кнопку для завершения ...");
Console.ReadKey();
