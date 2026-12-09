using Oqtane.Models;
using Oqtane.Modules;
using Oqtane.Shared;
using System.Collections.Generic;

namespace OpenEug.TenTrees.Module.Grower
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Grower",
            Description = "Grower management for 10 Trees program - track active status and program exits",
            Version = "2.14.0",
            ServerManagerType = "",
            ReleaseVersions = "1.0.0,1.0.1,1.0.2,1.0.3,1.0.4,1.0.5,2.1.0,2.2.0,2.3.0,2.4.0,2.5.0,2.6.0,2.7.0,2.8.0,2.9.0,2.9.1,2.10.0,2.12.0,2.13.0,2.14.0",
            Dependencies = "OpenEug.TenTrees.Module.Village.1.0.0",
            PackageName = "OpenEug.TenTrees.Module.Grower",
            Resources = new List<Resource>
            {
                new Resource { ResourceType = ResourceType.Stylesheet, Url = "~/leaflet/leaflet.css" },
                new Resource { ResourceType = ResourceType.Stylesheet, Url = "~/GardenMap.css" },
                new Resource { ResourceType = ResourceType.Script, Url = "~/leaflet/leaflet.js" },
                new Resource { ResourceType = ResourceType.Script, Url = "~/Module.js" }
            }
        };
    }
}
