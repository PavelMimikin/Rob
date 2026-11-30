using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Models.LocationBounds;
using Models.References;

namespace Models.Data.MapVisibleEntity
{
	public class MapVisibleEntitiesData : ReferenceMapData<BattleCharacterSlotDescription, MapVisibleEntityData>
	{
		[CompilerGenerated]
		private readonly ReadOnlyEnum<BattleCharacterSlotDescription> _003CEnum_003Ek__BackingField;

		public ReadOnlyEnum<BattleCharacterSlotDescription> Enum
		{
			[CompilerGenerated]
			get
			{
				return _003CEnum_003Ek__BackingField;
			}
		}

		public MapVisibleEntitiesData(ReadOnlyEnum<BattleCharacterSlotDescription> @enum, LocationBoundsModel locationBoundsModel)
			: base((IEnum<BattleCharacterSlotDescription>)null, (Func<BattleCharacterSlotDescription, MapVisibleEntityData>)null)
		{
		}
	}
}
