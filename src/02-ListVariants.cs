using Microsoft.AI.Foundry.Local;

namespace FoundryLocalDeepDive;

public static class ListVariants
{
    public static void Run(IModel model)
    {
        Console.WriteLine("Models in the catalog:");
        
        foreach (var variant in model.Variants)
        {
            Console.WriteLine($"- {variant.Alias} (DeviceType: {variant.Info.Runtime?.DeviceType})");
        }
    }
}