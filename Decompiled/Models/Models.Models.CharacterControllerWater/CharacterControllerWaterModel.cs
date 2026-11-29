using Models.Data;

namespace Models.Models.CharacterControllerWater;

public class CharacterControllerWaterModel
{
	private readonly BattleEntityIdData _waterZoneEntityIdByCollision;

	public bool Found { get; private set; }

	public float WaterZoneSurfacePlaneDistance { get; private set; }

	public bool FoundBySphereCast => false;

	public int WaterZoneEntityIdBySphereCast { get; private set; }

	public bool FoundByCollision => false;

	public int WaterZoneEntityIdByCollision => 0;

	public CharacterControllerWaterModel(BattleEntityIdData waterZoneEntityIdByCollision)
	{
	}

	public void Set(float waterZoneSurfacePlaneDistance)
	{
	}

	public void Clear()
	{
	}

	public void SetBySphereCast(int waterZoneEntityId)
	{
	}

	public void ClearBySphereCast()
	{
	}

	public void SetByCollision(int waterZoneEntityId)
	{
	}

	public void ClearByCollision()
	{
	}
}
