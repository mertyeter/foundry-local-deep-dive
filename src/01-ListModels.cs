using Microsoft.AI.Foundry.Local;

namespace FoundryLocalDeepDive;

public static class ListModels
{
    public static async Task Run(ICatalog catalog)
    {
        var models = await catalog.ListModelsAsync();
        
        Console.WriteLine("Models in the catalog:");
        
        foreach (var model in models)
        {
            Console.WriteLine($"- {model.Alias} (ID: {model.Id})");
        }
    }
}