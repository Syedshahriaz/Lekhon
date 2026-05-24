using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace Lekhon.Layouts;

public class LayoutManager : ILayoutManager
{
    private readonly string _layoutsDirectory;

    public KeyboardLayout? CurrentLayout { get; private set; }

    public LayoutManager(string layoutsDirectory)
    {
        _layoutsDirectory = layoutsDirectory;
        if (!Directory.Exists(_layoutsDirectory))
        {
            Directory.CreateDirectory(_layoutsDirectory);
        }
    }

    public IEnumerable<string> GetAvailableLayouts()
    {
        if (!Directory.Exists(_layoutsDirectory)) return Enumerable.Empty<string>();
        return Directory.GetFiles(_layoutsDirectory, "*.json");
    }

    public void LoadLayout(string layoutFilePath)
    {
        if (!File.Exists(layoutFilePath))
            throw new FileNotFoundException($"Layout file not found: {layoutFilePath}");

        var json = File.ReadAllText(layoutFilePath);
        var layout = JsonConvert.DeserializeObject<KeyboardLayout>(json);
        
        if (layout != null)
        {
            CurrentLayout = layout;
        }
    }
}
