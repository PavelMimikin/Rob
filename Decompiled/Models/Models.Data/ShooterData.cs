using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Framework.Replication.Enum;
using Models.Data.MapVisibleEntity;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Building;

namespace Models.Data;

public class ShooterData : CompositeData
{
	public MapVisibleEntitiesData VisibleRobbers { get; }

	public IPrimitiveData<bool> IsSafeDoorUnlockInProcess { get; }

	public IPrimitiveData<bool> IsSafeDoorUnlocked { get; }

	public SetData<LocationBuildingDescription> HighlightedBuildings { get; }

	public ShooterData(ReadOnlyEnum<BattleCharacterSlotDescription> characterSlots, LocationBoundsModel locationBoundsModel, ReadOnlyEnum<LocationBuildingDescription> buildings)
	{
	}
}
