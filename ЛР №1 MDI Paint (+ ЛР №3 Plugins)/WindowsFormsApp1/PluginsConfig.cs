using System.Collections.Generic;

public class PluginConfig
{
    public bool AutoLoadAll { get; set; } = true;
    public Dictionary<string, bool> EnabledPlugins { get; set; } = new Dictionary<string, bool>();
}