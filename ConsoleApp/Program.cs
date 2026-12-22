
using Opc.UaFx.Client;

Console.WriteLine("Простейшее приложение связи с OPC-сервером");

var endpointUrl = "opc.tcp://127.0.0.1:49320";
var nodeId = "ns=2;s=ChannelSiemens.DeviceS7_1200.Start";

using var client = new OpcClient(endpointUrl);
client.Connect();

var value = client.ReadNode(nodeId);
Console.WriteLine($"Значение тега: {value.Value}");

client.Disconnect();


Console.WriteLine("Нажмите любую кнопку ...");
Console.ReadKey();