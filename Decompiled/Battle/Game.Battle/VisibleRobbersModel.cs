using Models.Data.MapVisibleEntity;

namespace Game.Battle;

public class VisibleRobbersModel
{
	public MapVisibleEntitiesData Entities { get; }

	public VisibleRobbersModel(MapVisibleEntitiesData entities)
	{
	}

	public bool TryGetVisibleRobber(int entityId, out MapVisibleEntityData visibleEntityData)
	{
		visibleEntityData = null;
		return false;
	}
}
