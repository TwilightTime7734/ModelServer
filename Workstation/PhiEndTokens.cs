using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using static WorkStationC_.AppFiles;

namespace WorkStationC_;

internal static class PhiEndTokens
{
    // Phi-3 exports can declare </s> as EOS even though the chat template uses <|end|>
    // and the tokenizer declares <|endoftext|> as EOS. GenAI accepts multiple EOS IDs.
    internal static bool Update(string modelPath)
    {
        string modelConfig = Path.Combine(modelPath, "config.json");
        if (!File.Exists(modelConfig)) return false;
        using var model = JsonDocument.Parse(File.ReadAllText(modelConfig));
        if (!model.RootElement.TryGetProperty("model_type", out var type)
            || type.ValueKind != JsonValueKind.String
            || type.GetString() is not ("phi3" or "phi3_v")) return false;

        string templatePath = Path.Combine(modelPath, "chat_template.jinja");
        if (!File.Exists(templatePath) || !File.ReadAllText(templatePath).Contains("<|end|>", StringComparison.Ordinal))
            return false;

        string tokenizerPath = Path.Combine(modelPath, "tokenizer_config.json");
        string generationPath = Path.Combine(modelPath, "generation_config.json");
        if (!File.Exists(tokenizerPath) || !File.Exists(generationPath))
            throw new InvalidOperationException("Phi chat requires tokenizer_config.json and generation_config.json to configure end tokens.");

        using var tokenizer = JsonDocument.Parse(File.ReadAllText(tokenizerPath));
        if (!tokenizer.RootElement.TryGetProperty("added_tokens_decoder", out var decoder) || decoder.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"Missing added_tokens_decoder in {tokenizerPath}.");
        Dictionary<string, long> ids = new(StringComparer.Ordinal);
        foreach (var item in decoder.EnumerateObject())
        {
            if (item.Value.ValueKind == JsonValueKind.Object
                && item.Value.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.String
                && long.TryParse(item.Name, NumberStyles.None, CultureInfo.InvariantCulture, out long id))
                ids[content.GetString()!] = id;
        }
        if (!ids.TryGetValue("<|end|>", out long end) || !ids.TryGetValue("<|endoftext|>", out long endOfText))
            throw new InvalidDataException($"Phi chat end tokens are missing from {tokenizerPath}.");

        var config = JsonNode.Parse(File.ReadAllText(generationPath)) as JsonObject
            ?? throw new InvalidDataException($"Expected a JSON object in {generationPath}.");
        List<long> eos = [];
        JsonNode? value = config["eos_token_id"];
        if (value is JsonArray array)
        {
            foreach (var item in array) eos.Add(ReadId(item, generationPath));
        }
        else if (value is not null) eos.Add(ReadId(value, generationPath));
        if (eos.Contains(end) && eos.Contains(endOfText)) return false;
        if (!eos.Contains(end)) eos.Add(end);
        if (!eos.Contains(endOfText)) eos.Add(endOfText);
        config["eos_token_id"] = new JsonArray(eos.Select(id => (JsonNode?)JsonValue.Create(id)).ToArray());
        WriteTextAtomically(generationPath, config.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        return true;
    }

    private static long ReadId(JsonNode? node, string path)
    {
        if (node is JsonValue value && value.TryGetValue<long>(out long id) && id >= 0) return id;
        throw new InvalidDataException($"Invalid eos_token_id in {path}.");
    }
}
