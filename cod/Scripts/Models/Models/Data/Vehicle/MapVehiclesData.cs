using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Models.LocationBounds;
using Models.References;

namespace Models.Data.Vehicle
{
	public class MapVehiclesData : ReferenceMapData<BattleCharacterSlotDescription, MapVehicleData>
	{
		public MapVehiclesData(ReadOnlyEnum<BattleCharacterSlotDescription> characterSlots, LocationBoundsModel locationBoundsModel)
			: base((IEnum<BattleCharacterSlotDescription>)null, (Func<BattleCharacterSlotDescription, MapVehicleData>)null)
		{
		}
	}
}
