using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.CumulativeCharger;
using Models.References.CumulativeObjects;

namespace Models.Models.CumulativeChargers
{
	public class CumulativeChargersModel
	{
		private readonly Dictionary<LocationCumulativeChargerDescription, CumulativeChargerModel> _models;

		public CumulativeChargerModel this[LocationCumulativeChargerDescription description]
		{
			get
			{
				return null;
			}
		}

		public CumulativeChargersModel(ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> cumulativeChargersData, ReadOnlyEnum<LocationCumulativeChargerDescription> descriptions)
		{
		}

		public void Reset()
		{
		}
	}
}
