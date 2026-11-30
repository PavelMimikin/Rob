using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Models.LocationConquestObjects;
using Models.References.ClanBattle;
using Models.References.Location;

namespace Models.Models.LocationConquestObjectsModels
{
	public class LocationConquestObjectsModels : ILocationConquestObjectsModels
	{
		private readonly Dictionary<LocationDescription, LocationConquestObjectsModel> _models;

		public LocationConquestObjectsModel this[LocationDescription location]
		{
			get
			{
				return null;
			}
		}

		public LocationConquestObjectsModels(ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> objectsData)
		{
		}
	}
}
