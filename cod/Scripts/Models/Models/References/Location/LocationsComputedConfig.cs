using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models;

namespace Models.References.Location
{
	public class LocationsComputedConfig
	{
		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<LocationDescription, ComputedLocationDescription> _003CComputedLocations_003Ek__BackingField;

		public ReadOnly.Dictionary<LocationDescription, ComputedLocationDescription> ComputedLocations
		{
			[CompilerGenerated]
			get
			{
				return _003CComputedLocations_003Ek__BackingField;
			}
		}

		public LocationsComputedConfig(global::Models.Models.References references)
		{
		}
	}
}
