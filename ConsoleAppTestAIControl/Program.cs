

using ConsoleAppTestAIControl;
using Microsoft.Extensions.DependencyInjection;
using Opc.Ua;
using Opc.Ua.Client;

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
    .AddSingleton<GeneralOpcClientService>();

await using var provider = services.BuildServiceProvider();

var service = provider.GetRequiredService<GeneralOpcClientService>();
using var session = await service.StartAsync(ct);

Console.WriteLine($"Подключено к серверу. ID сессии: {session.SessionId}");

ConveyorTools.Service = service;
await SampleOnOffMotor.FirstToolApp();


Console.WriteLine("Нажать любую кнопку для завершения ...");
Console.ReadKey();
