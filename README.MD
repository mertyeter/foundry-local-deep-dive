# Foundry Local Deep Dive

This session was presented live at **AI Connect Istanbul** on the **Kommunity** YouTube channel:
https://www.youtube.com/live/4HeAKeZPsr8

This repository contains hands-on .NET samples for local AI workflows with:

- Microsoft Foundry Local
- OpenAI-compatible clients
- Microsoft Agent Framework
- Qdrant vector search
- Ollama embeddings

The app is menu-driven and runs one scenario at a time.

## Project Structure

- `src/Program.cs`: sample selector and app entry point
- `src/01-ListModels.cs`: list models from local Foundry catalog
- `src/02-ListVariants.cs`: list runtime variants for selected model
- `src/03-LoadModel.cs`: basic interactive chat loop
- `src/04-LoadModelWithPersona.cs`: streaming chat with a fixed persona
- `src/05-Agents.cs`: multi-agent flow (analyst -> developer -> reviewer)
- `src/06-BasicRag.cs`: RAG with Ollama embeddings + Qdrant retrieval
- `src/07-CustomModels.cs`: load/chat with a custom compiled local model
- `src/QdrantIngest.cs`: ingest Star Wars data into Qdrant
- `olive-ai/Olive.sh`: example Olive command for Gemma compilation
- `olive-ai/InferenceModel.json`: model metadata for custom model loading

## Requirements

1. .NET SDK supporting `net10.0`
2. Foundry Local running at `http://localhost:8080`
3. Ollama with `embeddinggemma` available at `http://localhost:11434/v1`
4. Qdrant with gRPC enabled (default used here: `6334`)

Example Qdrant run command:

```bash
docker run -p 6333:6333 -p 6334:6334 qdrant/qdrant
```

## Build and Run

From the `src` folder:

```bash
dotnet restore
dotnet build
dotnet run
```

Menu options:

1. List Models
2. List Variants
3. Load Model
4. Load Model with Persona
5. Agents
6. Basic RAG
7. Custom Models

Hidden option:

- `q` -> run Qdrant ingestion (`QdrantIngest.Run`) required before option 6.

## Samples at a Glance

- **1-2**: inspect available models and variants (`phi-4-mini` is the default model for options 1-6).
- **3-4**: interactive local chat (option 4 streams output with persona).
- **5**: chained multi-agent workflow (requirements -> implementation -> review verdict).
- **6**: RAG over Qdrant (`star_wars` collection; ingest first with `q`).
- **7**: custom compiled model flow using a separate Foundry Local configuration.

## Custom Model Compilation (Olive)

`olive-ai/Olive.sh` demonstrates compilation for:

- `google/gemma-2-2b-it`
- CPU + INT4
- ONNX GenAI artifacts

After compilation, align generated artifacts with `olive-ai/InferenceModel.json` and your configured model cache directory.

## Dependencies

Direct NuGet references are defined in `src/foundry-local-deep-dive.csproj`:

- `Microsoft.AI.Foundry.Local` `1.0.0`
- `Microsoft.Agents.AI.OpenAI` `1.3.0`
- `Qdrant.Client` `1.17.0`

To inspect current direct + transitive dependencies on your machine:

```bash
cd src
dotnet list package --include-transitive
```

## Troubleshooting

- Build fails for target framework: install a .NET SDK that supports `net10.0`.
- Cannot connect to Foundry endpoint: verify Foundry Local is running on `http://localhost:8080`.
- RAG fails with missing collection: run `q` first to create/populate `star_wars`.
- Embedding calls fail: verify Ollama is running and `embeddinggemma` is installed.
- Custom model not found: update `ModelCacheDir` / model id matching in `src/07-CustomModels.cs`.
