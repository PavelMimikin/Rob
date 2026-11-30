using System.Collections.Generic;
using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Data.Clan;
using Models.References.ClanBattle;
using Models.References.Location;

namespace Models.Models.LocationConquestObjects
{
	public class LocationConquestObjectsModel
	{
		private readonly ListData<ClanConquestObjectPublicData> _data;

		private readonly Dictionary<ClanConquestObjectTypeDescription, ClanConquestObjectPublicData> _objectTypeData;

		public IData Data
		{
			get
			{
				return null;
			}
		}

		public ClanConquestObjectPublicData this[ClanConquestObjectTypeDescription objectType]
		{
			get
			{
				return null;
			}
		}

		public LocationConquestObjectsModel(LocationDescription location)
		{
		}

		public LocationConquestObjectsModel(LocationDescription location, ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> objectsData)
		{
		}
	}
}
