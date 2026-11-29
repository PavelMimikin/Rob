using Framework.Core.Collections;
using Models.Models;

namespace Models.References.Location;

public class LocationsComputedConfig
{
	public ReadOnly.Dictionary<LocationDescription, ComputedLocationDescription> ComputedLocations { get; }

	public LocationsComputedConfig(global::Models.Models.References references)
	{
	}
}
