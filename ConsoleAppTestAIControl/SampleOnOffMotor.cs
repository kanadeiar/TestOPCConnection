using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Opc.Ua;
using OpenAI;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ConsoleAppTestAIControl;

public static class SampleOnOffMotor
{
    public static async Task FirstToolApp()
    {
        var endpoint = "https://polza.ai/api/v1";
        var model = "qwen/qwen3.5-9b";
        var apiKey = "pza_Qog-GF_ZAd0lW0OJEH2_GK5_IJaxGbiN";

        var chatClient = new OpenAIClient(new ApiKeyCredential(apiKey), new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
            .GetChatClient(model)
            .AsIChatClient();

        var instructions = """
Вы — ассистент управления конвейером производственной линии.
Помогаете отслеживать состояние конвейера и производства, отвечаете кратко.
Вызывайте инструмент только когда пользователь попросил это.
Отвечайте строго по данным инструмента. Если нужных данных нет,
честно скажите об этом и попросите назвать точные данные.
Никогда не придумывайте новое оборудование, производство и инструменты.
Не описывайте вызовы инструментов словами, просто дайте ответ.
Ты умеешь запускать и останавливать конвейер, а также смотреть его состояние работы.
""";

        var agent = chatClient.AsAIAgent(
            name: "ProductionAssistant",
            instructions: instructions,
            tools: 
            [
                AIFunctionFactory.Create(ConveyorTools.GetConeyorState),
                AIFunctionFactory.Create(ConveyorTools.ConeyorStart),
                AIFunctionFactory.Create(ConveyorTools.ConeyorStop),
            ]
        );

        var session = await agent.CreateSessionAsync();

        Console.WriteLine($"Агент: {agent.Name} на звязи");
        Console.WriteLine("=== Режим чата ===");

        while (true)
        {
            Console.Write("Вопрос агенту (пусто для выхода)>: ");
            var question = Console.ReadLine();
            if (string.IsNullOrEmpty(question))
                break;

            try
            {
                var reply = (await agent.RunAsync(question, session)).Text;

                Console.WriteLine($"Агент: {reply}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex}");
            }
        }

        //Console.WriteLine("*** Обычный вызов");

        //var question1 = "В каком состоянии сейчас конвейер?";
        //Console.WriteLine($"Пользователь: {question1}");
        //Console.WriteLine($"Агент: {(await agent.RunAsync(question1, session)).Text}");

        //Console.WriteLine("Нажать кнопку для запуска ...");
        //Console.ReadKey();

        //var command1 = "Запусти конвейер";
        //Console.WriteLine($"Пользователь: {command1}");
        //Console.WriteLine($"Агент: {(await agent.RunAsync(command1, session)).Text}");

        //Console.WriteLine($"Пользователь: {question1}");
        //Console.WriteLine($"Агент: {(await agent.RunAsync(question1, session)).Text}");

        //Console.WriteLine("Нажать кнопку для остановки ...");
        //Console.ReadKey();

        //var command2 = "Останови конвейер";
        //Console.WriteLine($"Пользователь: {command2}");
        //Console.WriteLine($"Агент: {(await agent.RunAsync(command2, session)).Text}");

        //Console.WriteLine($"Пользователь: {question1}");
        //Console.WriteLine($"Агент: {(await agent.RunAsync(question1, session)).Text}");
    }
}

public static class ConveyorTools
{
    public static GeneralOpcClientService? Service { get; set; }

    [Description("""
Возвращает текущее рабочее состояние конвейера.
Результат в виде текста - работает или остановлен.
""")]
    public static async Task<string> GetConeyorState()
    {
        //Console.WriteLine(">> вызов GetConeyorState");
        if (Service == null) return "Нет доступа к оборудованию";

        var work = await Service.WorkReadAsync();

        //Console.WriteLine($">> вызов GetConeyorState. значение Work: {work.WrappedValue} (Статус: {work.StatusCode})");
        return $"Текущее значение Work: {work.WrappedValue} (Статус: {work.StatusCode})";
    }

    [Description("""
Отправляет команду запустить двигатель работы конвейера.
Результат - успешность запуска конвейера в виде текста.
""")]
    public static async Task<string> ConeyorStart()
    {
        //Console.WriteLine(">> вызов ConeyorStart");
        if (Service == null) return "Нет доступа к оборудованию";

        var result = await Service.CommandStartAsync(CancellationToken.None);

        //Console.WriteLine($">> вызов ConeyorStart. Результат записи старта работы конвейера: {result}");
        return $"Результат записи старта работы конвейера: {result}";
    }

    [Description("""
Отправляет команду остановить двигатель работы конвейера.
Результат - успешность остановки конвейера в виде текста.
""")]
    public static async Task<string> ConeyorStop()
    {
        //Console.WriteLine(">> вызов ConeyorStop");
        if (Service == null) return "Нет доступа к оборудованию";

        var result = await Service.CommandStopAsync(CancellationToken.None);

        //Console.WriteLine($">> вызов ConeyorStart. Результат записи стопа работы конвейера: {result}");
        return $"Результат записи стопа работы конвейера: {result}";
    }
}
