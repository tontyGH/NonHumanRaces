using Barotrauma.Plugins;

namespace NonHumanRaces;
public interface IDependency<Plugin> : IDisposable where Plugin : IBarotraumaPlugin {
    void Init(Plugin plugin, DebugLogger logger);
}