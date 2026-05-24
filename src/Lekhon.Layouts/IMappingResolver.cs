namespace Lekhon.Layouts;

public interface IMappingResolver
{
    string? ResolveMapping(string buffer);
    bool IsPartialMatch(string buffer);
}
