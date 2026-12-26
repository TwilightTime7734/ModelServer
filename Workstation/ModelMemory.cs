using System.Text.Json;

namespace WorkStationC_;

// Sizes the model's working memory (KV cache): how much GPU memory to reserve, and roughly how many
// tokens of conversation that holds, from the model's config.json.
internal static class ModelMemory
{
    // Kept free beside the weights and the cache: vision encoder, temporary buffers, driver use.
    private const ulong SafetyMarginBytes = 2UL << 30;
    private const int MaxCacheGigabytes = 16;
    private const ulong BytesPerGigabyte = 1UL << 30;
    internal const int NativeMaxCacheGigabytes = 5;

    internal static IReadOnlyList<(string Label, int? Tokens)> KvCacheSizes { get; } =
    [
        ("4k", 4 * 1024),
        ("8k", 8 * 1024),
        ("16k", 16 * 1024),
        ("32k", 32 * 1024),
        ("64k", 64 * 1024),
        ("128k", 128 * 1024),
        ("256k - Native Max", null),
    ];

    internal static IReadOnlyList<(string Label, int? Bits)> KvCachePrecisions { get; } =
    [
        ("Auto", null),
        ("f16", 16),
        ("u8", 8),
        ("u4", 4),
    ];

    // Whole gigabytes that fit after the weights and the safety margin; at least 1.
    internal static int CacheGigabytes(ulong gpuMemoryBytes, ulong weightBytes)
    {
        if (gpuMemoryBytes <= weightBytes + SafetyMarginBytes) return 1;
        ulong free = gpuMemoryBytes - weightBytes - SafetyMarginBytes;
        return (int)Math.Clamp(free >> 30, 1, MaxCacheGigabytes);
    }

    internal static int CacheGigabytesForContext(
        ulong gpuMemoryBytes, ulong weightBytes, long bytesPerToken, int contextTokens, int minimumCacheGigabytes = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bytesPerToken);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(contextTokens);
        if (minimumCacheGigabytes is < 1 or > MaxCacheGigabytes)
            throw new ArgumentOutOfRangeException(nameof(minimumCacheGigabytes));
        ulong requiredBytes = checked((ulong)bytesPerToken * (uint)contextTokens);
        ulong requiredGigabytes = 1 + (requiredBytes - 1) / BytesPerGigabyte;
        int requested = Math.Max(minimumCacheGigabytes, (int)Math.Min((ulong)MaxCacheGigabytes, requiredGigabytes));
        return Math.Min(requested, CacheGigabytes(gpuMemoryBytes, weightBytes));
    }

    // modelPath is a model folder, or a .gguf file, which carries these numbers in its own header.
    internal static int? NativeContextTokens(string modelPath)
    {
        if (GgufFile.IsGguf(modelPath)) return GgufFile.TryRead(modelPath)?.ContextTokens;
        string config = Path.Combine(modelPath, "config.json");
        if (!File.Exists(config)) return null;
        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(config));
            var text = json.RootElement.TryGetProperty("text_config", out var nested) ? nested : json.RootElement;
            foreach (string name in new[] { "max_position_embeddings", "max_sequence_length", "n_positions", "seq_length" })
            {
                if (text.TryGetProperty(name, out var value) && value.TryGetInt64(out long tokens) && tokens > 0)
                    return (int)Math.Min(int.MaxValue, tokens);
            }
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    // Cache bytes for one token: keys and values for every full-attention layer.
    // Models such as Qwen3.5 use fixed-size linear-attention layers, which do not grow with the conversation.
    internal static long? BytesPerToken(string modelPath, int precisionBits)
    {
        if (precisionBits is not (4 or 8 or 16)) throw new ArgumentOutOfRangeException(nameof(precisionBits));
        if (GgufFile.IsGguf(modelPath))
            return GgufFile.TryRead(modelPath)?.KvValuesPerToken is { } values ? (values * precisionBits + 7) / 8 : null;
        string config = Path.Combine(modelPath, "config.json");
        if (!File.Exists(config)) return null;
        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(config));
            var text = json.RootElement.TryGetProperty("text_config", out var nested) ? nested : json.RootElement;
            int layers = Int(text, "num_hidden_layers");
            if (text.TryGetProperty("layer_types", out var types) && types.ValueKind == JsonValueKind.Array)
                layers = types.EnumerateArray().Count(type => type.GetString() == "full_attention");
            int heads = Int(text, "num_attention_heads");
            int kvHeads = Int(text, "num_key_value_heads");
            if (kvHeads == 0) kvHeads = heads;
            int headDim = Int(text, "head_dim");
            if (headDim == 0 && heads > 0) headDim = Int(text, "hidden_size") / heads;
            if (layers == 0 || kvHeads == 0 || headDim == 0) return null;
            long valuesPerToken = 2L * layers * kvHeads * headDim;
            return (valuesPerToken * precisionBits + 7) / 8;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    internal static int? ContextTokens(string modelPath, int cacheGigabytes, int precisionBits) =>
        BytesPerToken(modelPath, precisionBits) is { } perToken
            ? (int)Math.Min(int.MaxValue, ((long)cacheGigabytes << 30) / perToken)
            : null;

    private static int Int(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.TryGetInt32(out int number) ? number : 0;
}
