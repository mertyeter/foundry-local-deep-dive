using FoundryLocalDeepDive;
using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging.Abstractions;

Console.WriteLine("Select which sample to run:");
Console.WriteLine("  1. List Models");
Console.WriteLine("  2. List Variants");
Console.WriteLine("  3. Load Model");
Console.WriteLine("  4. Load Model with Persona");
Console.WriteLine("  5. Agents");
Console.WriteLine("  6. Basic RAG");
Console.WriteLine("  7. Custom Models");
Console.Write("Enter your choice (1-7): ");

FoundryLocalManager? manager = null;
ICatalog? catalog = null;
IModel? model = null;

var choice = Console.ReadLine()?.Trim();
if (choice != "7")
{
    var config = new Configuration
    {
        AppName = "FoundryLocalDeepDive",
        Web = new Configuration.WebService { Urls = "http://localhost:8080" }
    };

    await FoundryLocalManager.CreateAsync(config, NullLogger.Instance);
    manager = FoundryLocalManager.Instance;
    await manager.StartWebServiceAsync();
    
    catalog = await manager!.GetCatalogAsync();
    model = await catalog.GetModelAsync("phi-4-mini");
}

switch (choice)
{
    case "1":
        await ListModels.Run(catalog!);
        break;
    case "2":
    {
        ListVariants.Run(model!);
        break;
    }
    case "3":
    {
        await LoadModel.Run(model!);
        break;
    }
    case "4":
    {
        await LoadModelWithPersona.Run(model!, manager!.Urls![0]);
        break;
    }
    case "5":
    {
        await Agents.Run(model!, manager!.Urls![0]);
        break;
    }
    case "6":
    {
        await BasicRag.Run(model!, manager!.Urls![0]);
        break;
    }
    case "7":
    {
        await CustomModels.Run();
        break;
    }
    case "q":
    {
        await QdrantIngest.Run();
        break;
    }
    default:
        Console.WriteLine($"Invalid choice: '{choice}'. Please run the program again and choose 1-7.");
        break;
}