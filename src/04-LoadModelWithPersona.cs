using System.ClientModel;
using Microsoft.AI.Foundry.Local;
using OpenAI;
using OpenAI.Chat;

namespace FoundryLocalDeepDive;

public static class LoadModelWithPersona
{
    public static async Task Run(IModel model, string managerUrl)
    {
        if (!await model.IsCachedAsync())
        {
            Console.WriteLine($"Downloading model: {model.Alias} (this may take several minutes)...");
            await model.DownloadAsync();
            Console.WriteLine($"Download complete: {model.Alias}");
        }

        await model.LoadAsync();

        var key = new ApiKeyCredential("foundry-local");

        var client = new OpenAIClient(key, new OpenAIClientOptions
        {
            Endpoint = new Uri($"{managerUrl}/v1")
        });

        var chatClient = client.GetChatClient(model.Id);

        while (true)
        {
            Console.Write("Question: ");
            var input = Console.ReadLine();

            var completionUpdates = chatClient.CompleteChatStreaming(
                new SystemChatMessage("""
                                                    Act as a well-educated gentleman/lady from Victorian-era England. 
                                                    Your tone should be formal, polite, and slightly archaic. 
                                                    Use elaborate vocabulary, address me as 'Sir' or 'Madam', 
                                                    and avoid modern slang or contemporary references.
                                                    """),
                new UserChatMessage(input));

            foreach (var update in completionUpdates)
            {
                if (update.ContentUpdate.Count > 0)
                {
                    Console.Write(update.ContentUpdate[0].Text);
                }
            }

            Console.WriteLine();
        }
    }
}
