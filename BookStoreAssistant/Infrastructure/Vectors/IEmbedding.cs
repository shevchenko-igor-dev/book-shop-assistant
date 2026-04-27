using OpenAI.Embeddings;

namespace BookStoreAssistant.Infrastructure.Vectors;

public interface IEmbedding
{
    Task<float[]> Embed(string input, CancellationToken ct);
}

public class OpenAiEmbedding(EmbeddingClient embeddingClient): IEmbedding
{
    public async Task<float[]> Embed(string input, CancellationToken ct)
    {
        var vector = await embeddingClient.GenerateEmbeddingAsync(
            input,
            new EmbeddingGenerationOptions { Dimensions = 3072 },
            ct
        );
        return vector.Value.ToFloats().ToArray();
    }
}