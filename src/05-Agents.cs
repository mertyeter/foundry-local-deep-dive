using Microsoft.AI.Foundry.Local;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace FoundryLocalDeepDive;

public static class Agents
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

        AIAgent businessAnalyst = chatClient.AsAIAgent(
            name: "BusinessAnalyst",
            instructions:
            """
            You are a business analyst. When given a topic or feature request,
            research it and produce clear, actionable requirements. Include the
            problem statement, target users, key user stories, functional and
            non-functional requirements, and acceptance criteria.
            Organize your findings as structured bullet points.
            """
        );

        AIAgent juniorDeveloper = chatClient.AsAIAgent(
            name: "JuniorDeveloper",
            instructions:
            """
            You are a junior .NET developer. Using the requirements provided
            by the business analyst, write clean, working code that implements
            the requested functionality. Prefer simple, readable solutions.
            Include brief inline comments explaining non-obvious logic.
            Do not invent requirements beyond what is given.
            """
        );

        AIAgent seniorDeveloper = chatClient.AsAIAgent(
            name: "SeniorDeveloper",
            instructions:
            """
            You are a senior .NET developer performing a code review.
            Review the code below for correctness, readability, performance,
            security, and adherence to the requirements.
            Provide a brief review verdict: APPROVE if the code is
            production-ready, or REQUEST CHANGES with specific, actionable feedback.
            """
        );

        const string topic = "A REST API endpoint that returns the current weather for a given city";
        
        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"Topic: {topic}");
        Console.WriteLine(new string('=', 60));
        
        Console.WriteLine("\n[BusinessAnalyst] Gathering requirements...");
        var requirements = await businessAnalyst.RunAsync(
            $"""
             Analyze the following feature request and produce a structured requirements document 
             (problem statement, target users, user stories, functional and non-functional requirements, 
             and acceptance criteria):
             
             {topic}
             """);
        Console.WriteLine($"\n--- Requirements ---\n{requirements}\n");
        
        Console.WriteLine("[JuniorDeveloper] Implementing the feature...");
        var implementation = await juniorDeveloper.RunAsync(
            $"""
             Using the following requirements, implement the feature with clean, working code. 
             Include brief inline comments explaining non-obvious logic.
             Requirements:
             
             {requirements}
             """);
        Console.WriteLine($"\n--- Implementation ---\n{implementation}\n");
        
        Console.WriteLine("[SeniorDeveloper] Reviewing the code...");
        var verdict = await seniorDeveloper.RunAsync(
            $"""
             Review the code below for correctness, readability, performance, security, 
             and adherence to the requirements. End with either APPROVE or REQUEST CHANGES 
             with specific, actionable feedback.
             
             Requirements:
             {requirements}

             Code:
             {implementation}
             """);
        Console.WriteLine($"\n--- Code Review Verdict ---\n{verdict}\n");
        
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("Multi-agent workflow complete!");

        // Cleanup: unload the model to release resources
        await model.UnloadAsync(default);
    }
}