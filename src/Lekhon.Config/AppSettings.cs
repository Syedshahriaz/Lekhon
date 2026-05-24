using Newtonsoft.Json;

namespace Lekhon.Config;

public class AppSettings
{
    [JsonProperty("activeLayout")]
    public string ActiveLayout { get; set; } = "phonetic.json";

    [JsonProperty("selectedFont")]
    public string SelectedFont { get; set; } = "SolaimanLipi";

    [JsonProperty("hotkey")]
    public string Hotkey { get; set; } = "Ctrl+Alt+B";

    [JsonProperty("startWithWindows")]
    public bool StartWithWindows { get; set; } = true;

    [JsonProperty("typingEnabled")]
    public bool TypingEnabled { get; set; } = true;
}
