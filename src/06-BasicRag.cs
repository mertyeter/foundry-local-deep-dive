using System.ClientModel;
using Microsoft.AI.Foundry.Local;
using OpenAI;
using OpenAI.Chat;
using Qdrant.Client;

namespace FoundryLocalDeepDive;

public static class BasicRag
{
    private const string _ollamaBaseUrl = "http://localhost:11434/v1";
    private const string _embeddingModel = "embeddinggemma";
    private const string _collectionName = "star_wars";

    public static async Task Run(IModel model,
                                 string managerUrl,
                                 string qdrantHost = "localhost",
                                 int qdrantGrpcPort = 6334,
                                 int topK = 3)
    {
        if (!await model.IsCachedAsync())
        {
            Console.WriteLine($"Downloading model: {model.Alias} (this may take several minutes)...");
            await model.DownloadAsync();
            Console.WriteLine($"Download complete: {model.Alias}");
        }

        await model.LoadAsync();

        var foundryClient = new OpenAIClient(
            new ApiKeyCredential("foundry-local"),
            new OpenAIClientOptions { Endpoint = new Uri($"{managerUrl}/v1") });

        var chatClient = foundryClient.GetChatClient(model.Id);
        
        var ollamaClient = new OpenAIClient(
            new ApiKeyCredential("ollama"),
            new OpenAIClientOptions { Endpoint = new Uri(_ollamaBaseUrl) });

        var embeddingClient = ollamaClient.GetEmbeddingClient(_embeddingModel);
        
        var qdrant = new QdrantClient(qdrantHost, qdrantGrpcPort);
        if (!await qdrant.CollectionExistsAsync(_collectionName))
        {
            throw new InvalidOperationException(
                $"Qdrant collection '{_collectionName}' not found. " +
                $"Run StarWarsQdrantIngest first to populate it.");
        }

        Console.WriteLine($"RAG ready. Chat: {model.Id} | Embeddings: {_embeddingModel} | Vector store: {_collectionName}");
        Console.WriteLine("Ask anything about Star Wars (empty input to exit).");
        Console.WriteLine();
        
        while (true)
        {
            Console.Write("Question: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }
            
            var queryEmbedding = await embeddingClient.GenerateEmbeddingAsync(input);
            var queryVector = queryEmbedding.Value.ToFloats().ToArray();
            
            var hits = await qdrant.SearchAsync(_collectionName, queryVector, limit: (ulong)topK);

            if (hits.Count == 0)
            {
                Console.WriteLine("No relevant context found in vector store.");
                Console.WriteLine();
                continue;
            }

            Console.WriteLine("Retrieved context:");
            foreach (var hit in hits)
            {
                Console.WriteLine($"  [{hit.Score:F4}] {hit.Payload["title"].StringValue}");
            }
            Console.WriteLine();
            
            var contextText = string.Join("\n\n", hits.Select(h =>
                $"### {h.Payload["title"].StringValue}\n{h.Payload["content"].StringValue}"));
            
            var completionUpdates = chatClient.CompleteChatStreaming(
                new SystemChatMessage($"""
                                       You are a nerd that know everything about Star Wars.
                                       Answer the user's question using ONLY the information provided in the context below.
                                       If the context does not contain enough information, say so.
                                       Context:
                                       {contextText}
                                       """),
                new UserChatMessage(input));

            Console.Write("Answer: ");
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