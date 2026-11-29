using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Barotrauma;
using Barotrauma.Extensions;
using HarmonyLib.Tools;
using NonHumanRaces;

public interface ISpeciesConfig : IDisposable {
    internal static Dictionary<Identifier, ISpeciesConfig> Configs = [];
    static ISpeciesConfig() {
        Type[] GetLoadableTypes(Assembly assembly) {
            try {
                return assembly.GetTypes();
            }
            catch(ReflectionTypeLoadException e) {
                return e.Types.Where((t) => t is not null).ToArray()!;
            }
        }

        GetLoadableTypes(Assembly.GetExecutingAssembly())
            .Where(type => typeof(ISpeciesConfig).IsAssignableFrom(type) && type.IsClass && !type.IsAbstract)
            .ForEach(type => {
                var instance = (ISpeciesConfig?)Activator.CreateInstance(type);
                if(instance is null) {
                    NHRPlugin.Logger.Warn($"Species config element \"${type}\" could not be constructed");
                    return;
                }

                foreach(Identifier identifier in instance.Identifiers.Distinct()) {
                    if(Configs.ContainsKey(identifier)) {
                        NHRPlugin.Logger.Warn($"Identifier {identifier} has conflicting registries for {Configs[identifier].GetType().FullName} (kept) and {type.FullName} (dropped)");
                        continue;
                    }
                    Configs[identifier] = instance;
                }
            });
    }

    Identifier[] Identifiers { get; }

    public bool Deprecated => Attribute.IsDefined(GetType(), typeof(ObsoleteAttribute));
    public string? DeprecatedReason => GetType().GetCustomAttribute<ObsoleteAttribute>()?.Message ;

    virtual void ApplyConfig(Prefab prefab, ContentXElement element) { }
    void IDisposable.Dispose() { GC.SuppressFinalize(this); }
}

public sealed class DisableDefaultHusk : ISpeciesConfig {
    public Identifier[] Identifiers => [
        "DisableDefaultAffliction".ToIdentifier(),
        "DisablesDefaultAffliction".ToIdentifier(), 
        "DisableDefaultAfflictions".ToIdentifier(),
        "DisablesDefaultAfflictions".ToIdentifier(), 
    ];
}