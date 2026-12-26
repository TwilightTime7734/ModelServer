namespace WorkStationC_;

internal sealed class ChatEndpoint
{
    private ChatEndpoint(Uri address, string apiVersion, string? apiKey)
    {
        Address = address;
        ApiVersion = apiVersion;
        ApiKey = apiKey;
    }

    public Uri Address { get; }
    public string ApiVersion { get; }
    public string? ApiKey { get; }
    public Uri ModelsUri => new(Address, $"{ApiVersion}/models");
    public Uri ChatCompletionsUri => new(Address, $"{ApiVersion}/chat/completions");
    public Uri ImageGenerationsUri => new(Address, $"{ApiVersion}/images/generations");

    public static ChatEndpoint OpenVino(Uri address) => new(Origin(address), "v3", null);

    private static Uri Origin(Uri address) => new(address.GetLeftPart(UriPartial.Authority) + "/", UriKind.Absolute);
}
