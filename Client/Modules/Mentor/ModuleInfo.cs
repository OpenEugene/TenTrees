using Oqtane.Models;
using Oqtane.Modules;

namespace OpenEug.TenTrees.Module.Mentor
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Mentor",
            Description = "Mentor user management — create, edit, activate/deactivate mentors and assign growers",
            Version = "2.13.0",
            ServerManagerType = "",
            ReleaseVersions = "1.0.0,1.0.1,1.0.2,1.0.3,1.0.4,1.0.5,2.1.0,2.2.0,2.3.0,2.4.0,2.5.0,2.6.0,2.13.0",
            Dependencies = "OpenEug.TenTrees.Module.Village.1.0.0",
            PackageName = "OpenEug.TenTrees.Module.Mentor"
        };
    }
}
