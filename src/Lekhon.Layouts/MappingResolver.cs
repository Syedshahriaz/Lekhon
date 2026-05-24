using System.Linq;

namespace Lekhon.Layouts;

public class MappingResolver : IMappingResolver
{
    private readonly ILayoutManager _layoutManager;

    public MappingResolver(ILayoutManager layoutManager)
    {
        _layoutManager = layoutManager;
    }

    public string? ResolveMapping(string buffer)
    {
        if (_layoutManager.CurrentLayout == null || string.IsNullOrEmpty(buffer))
            return null;

        _layoutManager.CurrentLayout.Mappings.TryGetValue(buffer, out var result);
        return result;
    }

    public bool IsPartialMatch(string buffer)
    {
        if (_layoutManager.CurrentLayout == null || string.IsNullOrEmpty(buffer))
            return false;

        // Check if any mapping key starts with the current buffer (for multi-key matching)
        return _layoutManager.CurrentLayout.Mappings.Keys.Any(k => k.StartsWith(buffer) && k.Length > buffer.Length);
    }
}
