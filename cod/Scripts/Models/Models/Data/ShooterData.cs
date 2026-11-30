using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Framework.Replication.Enum;
using Models.Data.MapVisibleEntity;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Building;

namespace Models.Data
{
	public class ShooterData : CompositeData
	{
		[CompilerGenerated]
		private readonly MapVisibleEntitiesData _003CVisibleRobbers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSafeDoorUnlockInProcess_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSafeDoorUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<LocationBuildingDescription> _003CHighlightedBuildings_003Ek__BackingField;

		public MapVisibleEntitiesData VisibleRobbers
		{
			[CompilerGenerated]
			get
			{
				return _003CVisibleRobbers_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSafeDoorUnlockInProcess
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSafeDoorUnlockInProcess_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSafeDoorUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSafeDoorUnlocked_003Ek__BackingField;
			}
		}

		public SetData<LocationBuildingDescription> HighlightedBuildings
		{
			[CompilerGenerated]
			get
			{
				return _003CHighlightedBuildings_003Ek__BackingField;
			}
		}

		public ShooterData(ReadOnlyEnum<BattleCharacterSlotDescription> characterSlots, LocationBoundsModel locationBoundsModel, ReadOnlyEnum<LocationBuildingDescription> buildings)
		{
		}
	}
}
