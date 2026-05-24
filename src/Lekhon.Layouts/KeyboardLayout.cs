using System.Collections.Generic;
using Newtonsoft.Json;

namespace Lekhon.Layouts;

public class KeyboardLayout
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("version")]
    public string Version { get; set; } = string.Empty;

    [JsonProperty("mappings")]
    public Dictionary<string, string> Mappings { get; set; } = new();
}
