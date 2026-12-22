using Microsoft.Extensions.AI;
using OllamaSharp;

namespace InterviewTrainer.Api.Ai;

public class EmbeddingService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _gen;

    public EmbeddingService(IConfiguration config)
    {
        _gen = new OllamaApiClient(
            new Uri(config["Ollama:Endpoint"]!),
            config["Ollama:EmbeddingModel"]!);
    }

    public async Task<float[]> CreateAsync(string text)
    {
        ReadOnlyMemory<float> vector = await _gen.GenerateVectorAsync(text);
        return vector.ToArray();
    }
}