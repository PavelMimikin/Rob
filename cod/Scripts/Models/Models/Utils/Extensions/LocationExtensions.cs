using Models.Models;
using Models.References.Access;
using Models.References.Building;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class LocationExtensions
	{
		public static bool TryGetBuildingByAccessEntity(this LocationDescription location, LocationAccessEntityDescription locationAccessEntityDescription, out LocationBuildingDescription locationBuildingDescription)
		{
			locationBuildingDescription = null;
			return false;
		}

		public static bool TryGetAccessEntityByLockedEntityId(this LocationDescription location, int entityId, out LocationAccessEntityDescription locationAccessEntityDescription)
		{
			locationAccessEntityDescription = null;
			return false;
		}

		public static ComputedLocationDescription GetComputedLocation(this LocationDescription location)
		{
			return null;
		}

		public static ComputedLocationDescription GetComputedLocation(this LocationDescription location, ComputedReferences computedReferences)
		{
			return null;
		}
	}
}
