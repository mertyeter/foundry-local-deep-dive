using Betalgo.Ranul.OpenAI.ObjectModels.RequestModels;
using Microsoft.AI.Foundry.Local;

namespace FoundryLocalDeepDive;

public static class LoadModel
{
    public static async Task Run(IModel model)
    {
        if (!await model.IsCachedAsync())
        {
            Console.WriteLine($"Downloading model: {model.Alias} (this may take several minutes)...");
            await model.DownloadAsync();
            Console.WriteLine($"Download complete: {model.Alias}");
        }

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