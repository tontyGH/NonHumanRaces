using System.Reflection;
using System.Runtime.Loader;
using Barotrauma;
using Barotrauma.Plugins;

namespace NonHumanRaces;

public partial class NHRPlugin {
    private List<IDependency<NHRPlugin>> _dependencies = [];
    private Assembly _assembly = null!;
    private AssemblyLoadContext _assemblyContext = null!;
    private Assembly Assembly => _assembly ?? Assembly.GetExecutingAssembly();
    private AssemblyLoadContext AssemblyContext => _assemblyContext ?? AssemblyLoadContext.GetLoadContext(Assembly)!;

    const string RunContext = 
    #if CLIENT
    "Client"
    #else
    "Server"
    #endif
    ;

    private void MountDependencies() {
        TryMountDependency("luaforbarotrauma".ToIdentifier(), $"LuaExtension{RunContext}.dll");
    }

    private void UnmountDependencies() {
        foreach(var cleanup in _dependencies) {
           cleanup.Dispose();
        }
        _dependencies.Clear();
        _assembly = null!;
    }

    private void TryMountDependency(Identifier identifier, string assemblyName) {
        if(!ContentPackageRetrievalService.IsDependencyPresent(identifier)) {
            return;
        }
        // try {
            var dependencyAssembly = AssemblyContext.LoadFromAssemblyPath(Path.Join(
                Assembly.Location[..^Path.GetFileName(Assembly.Location).Length],
                assemblyName
            ));

            var extensionTypes = SafeGetAssemblyTypes(dependencyAssembly).Where((type) => type.IsAssignableTo(typeof(IDependency<NHRPlugin>))).ToArray();
            if(extensionTypes.Length == 0) {
                throw new InvalidOperationException("Couldn't find any dependencies");
            }
            foreach(var dependencyType in extensionTypes) {
                var dependency = (IDependency<NHRPlugin>)Activator.CreateInstance(dependencyType)!;
                dependency.Init(this, DebugLogger.Get($"{dependencyType.Namespace}"));
                _dependencies.Add(dependency);
            }
        // }
        // catch(Exception e) {
        //     DebugConsole.ThrowError($"Failed to mount {assemblyName}", e);
        // }
    }

    private Type[] SafeGetAssemblyTypes(Assembly assembly) {
        try {
            return assembly.GetTypes();
        } 
        catch(ReflectionTypeLoadException e) {
            DebugConsole.ThrowError($"Fetching types for {assembly.FullName} threw an error", e);
            return e.Types.Where(t => t is not null).ToArray()!;
        }
    } 
}