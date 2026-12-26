using System.Text;
using System.Text.RegularExpressions;

namespace WorkStationC_;

// The few facts Workstation needs from a GGUF file's header: what it is, its context size, and how much
// working memory (KV cache) one token takes. A GGUF file has no config.json to read these from.
internal sealed partial record GgufFile(string Architecture, string Type, int? ContextTokens, long? KvValuesPerToken, double WeightBytes)
{
    [GeneratedRegex(@"^(?<name>.*)-(?<part>\d{5})-of-(?<count>\d{5})\.gguf$", RegexOptions.IgnoreCase)]
    private static partial Regex SplitName();

    // A vision projector, LoRA adapter, or calibration file that goes with a model but is not one.
    internal bool IsCompanion => Architecture == "clip" || Type is "mmproj" or "adapter" or "imatrix";

    internal static bool IsGguf(string path) => Path.GetExtension(path).Equals(".gguf", StringComparison.OrdinalIgnoreCase);

    // False for companion files and for the later parts of a split model; OVMS is given the first part only.
    internal static bool IsMainModelName(string path)
    {
        string name = Path.GetFileName(path);
        return IsGguf(name)
            && !name.Contains("mmproj", StringComparison.OrdinalIgnoreCase)
            && !name.Contains("imatrix", StringComparison.OrdinalIgnoreCase)
            && (SplitName().Match(name) is not { Success: true } split || split.Groups["part"].Value == "00001");
    }

    // The size of the model, including every part when it is split.
    internal static ulong GetSize(string path) => FindParts(path).Aggregate(0UL, (total, file) => total + (ulong)new FileInfo(file).Length);

    // GPU memory to count for the weights. OpenVINO unpacks some formats into larger ones, so this can exceed the
    // file size. OVMS adds 10% to the memory in use when it checks whether the KV cache fits; do the same.
    internal static ulong GetMemoryBytes(string path) => (ulong)(1.1 * FindParts(path)
        .Sum(file => Math.Max(new FileInfo(file).Length, TryRead(file)?.WeightBytes ?? 0)));

    // Bytes for each weight once loaded, by GGUF tensor type (OpenVINO's src/frontends/gguf/docs/quantization.md).
    private static double LoadedBytesPerWeight(uint tensorType) => tensorType switch
    {
        0 => 4, // F32
        1 or 30 => 2, // F16, BF16
        2 => 18 / 32.0, // Q4_0
        3 => 20 / 32.0, // Q4_1
        6 or 8 => 34 / 32.0, // Q5_0, Q8_0
        7 => 36 / 32.0, // Q5_1
        10 => 128 / 256.0, // Q2_K
        11 => 160 / 256.0, // Q3_K
        12 => 152 / 256.0, // Q4_K
        13 => 272 / 256.0, // Q5_K
        14 => 288 / 256.0, // Q6_K
        _ => 0, // Unknown: the file size is used instead.
    };

    private static string[] FindParts(string path)
    {
        var split = SplitName().Match(Path.GetFileName(path));
        if (!split.Success) return [path];
        string pattern = $"{split.Groups["name"].Value}-?????-of-{split.Groups["count"].Value}.gguf";
        return Directory.GetFiles(Path.GetDirectoryName(Path.GetFullPath(path))!, pattern);
    }

    // Returns null when the file is not a readable GGUF file.
    internal static GgufFile? TryRead(string path)
    {
        try
        {
            using FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16);
            using BinaryReader reader = new(stream);
            if (reader.ReadUInt32() != 0x46554747 || reader.ReadUInt32() < 2) return null; // "GGUF", version 2 or newer.
            ulong tensors = reader.ReadUInt64();
            ulong count = reader.ReadUInt64();
            Dictionary<string, object> values = [];
            for (ulong i = 0; i < count; i++)
            {
                string key = ReadString(reader);
                if (ReadValue(reader, reader.ReadUInt32()) is { } value) values[key] = value;
            }
            double weightBytes = 0;
            for (ulong i = 0; i < tensors; i++)
            {
                SkipString(reader); // Name.
                double weights = 1;
                for (uint dimensions = reader.ReadUInt32(); dimensions > 0; dimensions--) weights *= reader.ReadUInt64();
                weightBytes += weights * LoadedBytesPerWeight(reader.ReadUInt32());
                reader.ReadUInt64(); // Position in the file.
            }
            return Describe(values, weightBytes);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static GgufFile Describe(Dictionary<string, object> values, double weightBytes)
    {
        string architecture = values.GetValueOrDefault("general.architecture") as string ?? string.Empty;
        long[] Numbers(string name) => values.GetValueOrDefault($"{architecture}.{name}") switch
        {
            long number => [number],
            long[] numbers => numbers,
            _ => [],
        };
        long Number(string name) => Numbers(name).FirstOrDefault();

        // Extra next-token-prediction layers are not used for ordinary generation.
        long layers = Number("block_count") - Number("nextn_predict_layers");
        // Qwen3.5-style models keep a growing cache only in every Nth layer.
        long interval = Math.Max(1, Number("full_attention_interval"));
        long heads = Numbers("attention.head_count").DefaultIfEmpty().Max();
        long[] kvHeads = Numbers("attention.head_count_kv");
        // One number applies to all layers; otherwise there is a number for each layer.
        long allKvHeads = kvHeads.Length > 1 ? kvHeads.Sum() : (kvHeads.Length == 1 ? kvHeads[0] : heads) * (layers / interval);
        long headSize = heads > 0 ? Number("embedding_length") / heads : 0;
        long keySize = Number("attention.key_length") is > 0 and var key ? key : headSize;
        long valueSize = Number("attention.value_length") is > 0 and var value ? value : headSize;
        long perToken = allKvHeads * (keySize + valueSize);
        long context = Number("context_length");
        return new(architecture, values.GetValueOrDefault("general.type") as string ?? string.Empty,
            context > 0 ? (int)Math.Min(int.MaxValue, context) : null,
            perToken > 0 ? perToken : null, weightBytes);
    }

    // Whole numbers become long, short lists of them long[], text string. Everything else is skipped and returns null.
    private static object? ReadValue(BinaryReader reader, uint type)
    {
        switch (type)
        {
            case 0: return (long)reader.ReadByte();
            case 1: return (long)reader.ReadSByte();
            case 2: return (long)reader.ReadUInt16();
            case 3: return (long)reader.ReadInt16();
            case 4: return (long)reader.ReadUInt32();
            case 5: return (long)reader.ReadInt32();
            case 6: reader.ReadSingle(); return null;
            case 7: reader.ReadByte(); return null;
            case 8: return ReadString(reader);
            case 10: return (long)Math.Min(long.MaxValue, reader.ReadUInt64());
            case 11: return reader.ReadInt64();
            case 12: reader.ReadDouble(); return null;
            case 9: break;
            default: throw new InvalidDataException("Unknown GGUF value type.");
        }

        uint itemType = reader.ReadUInt32();
        ulong count = reader.ReadUInt64();
        if (count > (ulong)reader.BaseStream.Length || itemType == 9) throw new InvalidDataException("Unsupported GGUF list.");
        List<long> numbers = [];
        for (ulong i = 0; i < count; i++)
        {
            if (itemType == 8) SkipString(reader); // Token lists have hundreds of thousands of entries.
            else if (ReadValue(reader, itemType) is long number && count <= 4096) numbers.Add(number);
        }
        return numbers.Count > 0 ? numbers.ToArray() : null;
    }

    private static long ReadLength(BinaryReader reader)
    {
        ulong length = reader.ReadUInt64();
        if (length > (ulong)(reader.BaseStream.Length - reader.BaseStream.Position)) throw new InvalidDataException("Damaged GGUF text.");
        return (long)length;
    }

    private static string ReadString(BinaryReader reader)
    {
        long length = ReadLength(reader);
        if (length > 1 << 24) throw new InvalidDataException("GGUF text is too long.");
        return Encoding.UTF8.GetString(reader.ReadBytes((int)length));
    }

    private static void SkipString(BinaryReader reader) => reader.BaseStream.Seek(ReadLength(reader), SeekOrigin.Current);
}
