namespace Lekhon.Config;

public interface ISettingsManager
{
    AppSettings Current { get; }
    void Save();
    void Load();
}
