using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Models.LocationBounds;
using Models.References;

namespace Models.Data.MapVisibleEntity;

public class MapVisibleEntitiesData : ReferenceMapData<BattleCharacterSlotDescription, MapVisibleEntityData>
{
	public ReadOnlyEnum<BattleCharacterSlotDescription> Enum { get; }

	public MapVisibleEntitiesData(ReadOnlyEnum<BattleCharacterSlotDescription> @enum, LocationBoundsModel locationBoundsModel)
		: base((IEnum<BattleCharacterSlotDescription>)null, (Func<BattleCharacterSlotDescription, MapVisibleEntityData>)null)
	{
	}
}
