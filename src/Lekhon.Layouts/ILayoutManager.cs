using System.Collections.Generic;

namespace Lekhon.Layouts;

public interface ILayoutManager
{
    KeyboardLayout? CurrentLayout { get; }
    IEnumerable<string> GetAvailableLayouts();
    void LoadLayout(string layoutFilePath);
}
