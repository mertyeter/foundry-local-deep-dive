using System.ClientModel;
using OpenAI;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace FoundryLocalDeepDive;

public static class QdrantIngest
{
    private const string _ollamaBaseUrl = "http://localhost:11434/v1";
    private const string _embeddingModel = "embeddinggemma";
    private const string _collectionName = "star_wars";

    private static readonly List<(string Title, string Content)> StarWarsKnowledgeBase =
    [
        ("The Jedi Order",
            "A noble order of protectors unified by their ability to tap into " +
            "the Light Side of the Force. The Jedi serve as guardians of peace " +
            "and justice in the galaxy, wielding lightsabers and following a " +
            "strict code of selflessness and detachment."),

        ("The Force",
            "An energy field created by all living things that surrounds us, " +
            "penetrates us, and binds the galaxy together. It consists of two " +
            "sides: the Light Side, fueled by harmony and knowledge, and the " +
            "Dark Side, fueled by fear, anger, and aggression."),

        ("Hyperspace Travel",
            "A dimension of space-time that allows starships to travel at speeds " +
            "exceeding the speed of light. Navigating hyperspace requires a " +
            "hyperdrive and precise calculations from a navicomputer to avoid " +
            "collisions with stars, planets, or other celestial bodies."),

        ("The Galactic Empire",
            "An autocratic regime that rose from the ashes of the Galactic " +
            "Republic. Governed by Emperor Palpatine, the Empire maintains " +
            "control through military might, including the Imperial Stormtrooper " +
            "corps and planet-destroying superweapons like the Death Star."),

        ("Lightsaber Combat",
            "The traditional art of wielding a plasma-bladed weapon. There are " +
            "seven classic forms of lightsaber combat, ranging from the " +
            "defensive Form III (Soresu) to the aggressive and unpredictable " +
            "Form VII (Juyo/Vaapad)."),

        ("The Sith",
            "An ancient order of Force-wielders devoted to the Dark Side. " +
            "Driven by passion, ambition, and the pursuit of power, the Sith " +
            "follow the Rule of Two: a master and an apprentice."),

        ("The Rebel Alliance",
            "A coalition of freedom fighters opposing the tyranny of the " +
            "Galactic Empire. Led by figures such as Mon Mothma, Princess " +
            "Leia Organa, and General Dodonna, the Rebellion ultimately " +
            "triumphs at the Battle of Endor."),
    ];

    public static async Task Run(string qdrantHost = "localhost", int qdrantGrpcPort = 6334)
    {
        var openAiClient = new OpenAIClient(
            new ApiKeyCredential("ollama"),
            new OpenAIClientOptions { Endpoint = new Uri(_ollamaBaseUrl) });

        var embeddingClient = openAiClient.GetEmbeddingClient(_embeddingModel);

        Console.WriteLine($"Embedding model: {_embeddingModel} via {_ollamaBaseUrl}");
        Console.WriteLine("Generating embeddings for Star Wars knowledge base...");

        var inputs = StarWarsKnowledgeBase
            .Select(x => $"{x.Title}\n{x.Content}")
            .ToList();

        var embeddingResponse = await embeddingClient.GenerateEmbeddingsAsync(inputs);
        var vectors = embeddingResponse.Value
            .Select(e => e.ToFloats().ToArray())
            .ToList();

        var vectorSize = (ulong)vectors[0].Length;
        Console.WriteLine($"Embedding dimensions: {vectorSize}");

        var qdrant = new QdrantClient(qdrantHost, qdrantGrpcPort);

        if (await qdrant.CollectionExistsAsync(_collectionName))
        {
            Console.WriteLine($"Collection '{_collectionName}' already exists. Deleting...");
            await qdrant.DeleteCollectionAsync(_collectionName);
        }

        await qdrant.CreateCollectionAsync(_collectionName, new VectorParams
        {
            Size = vectorSize,
            Distance = Distance.Cosine
        });

        var points = new List<PointStruct>(StarWarsKnowledgeBase.Count);
        for (var i = 0; i < StarWarsKnowledgeBase.Count; i++)
        {
            var (title, content) = StarWarsKnowledgeBase[i];

            points.Add(new PointStruct
            {
                Id = (ulong)(i + 1),
                Vectors = vectors[i],
                Payload =
                {
                    ["title"] = title,
                    ["content"] = content
                }
            });
        }

        var updateResult = await qdrant.UpsertAsync(_collectionName, points);
        Console.WriteLine($"Upsert status: {updateResult.Status}");
        Console.WriteLine($"{points.Count} Star Wars entries uploaded to '{_collectionName}'.");

        Console.Write("\nTry a semantic query (or empty to exit): ");
        var query = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(query))
        {
            return;
        }

        var queryVectorResp = await embeddingClient.GenerateEmbeddingAsync(query);
        var queryVector = queryVectorResp.Value.ToFloats().ToArray();

        var hits = await qdrant.SearchAsync(_collectionName, queryVector, limit: 3);
        Console.WriteLine("\nTop matches:");
        foreach (var hit in hits)
        {
            Console.WriteLine($"  [{hit.Score:F4}] {hit.Payload["title"].StringValue}");
        }
    }
}