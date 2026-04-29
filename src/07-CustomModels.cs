using Betalgo.Ranul.OpenAI.ObjectModels.RequestModels;
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging.Abstractions;

namespace FoundryLocalDeepDive;

public static class CustomModels
{
    public static async Task Run()
    {
        var config = new Configuration
        {
            AppName = "FoundryLocalDeepDiveCustomModels",
            LogLevel = LogLevel.Information,
            ModelCacheDir = "/Users/mertyeter/models/google"
        };

        await FoundryLocalManager.CreateAsync(config, NullLogger.Instance);
        var manager = FoundryLocalManager.Instance;

        var catalog = await manager.GetCatalogAsync();

        var cachedModels = await catalog.GetCachedModelsAsync();
        Console.WriteLine("Cached models:");
        foreach (var m in cachedModels) Console.WriteLine($"  {m.Id}");
        
        var model = cachedModels.FirstOrDefault(m => m.Id.Contains("gemma-2-2b-it"))
                    ?? throw new Exception("Compiled model not found. Verify the ModelCacheDir path.");

        await model.LoadAsync();
        
        var chatClient = await model.GetChatClientAsync();

        while (true)
        {
            Console.Write("Question: ");
            var input = Console.ReadLine();

            var chatMessage = new ChatMessage(role: "user", content: input!);
            var response = await chatClient.CompleteChatAsync([chatMessage]);

            Console.WriteLine(response.Choices.First().Message.Content);
        }
    }
}