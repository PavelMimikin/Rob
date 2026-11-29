using Models.References.Container;

namespace Models.Models.BuildingGroupLoot;

public class BuildingGroupLootModel
{
	private const int _limit = 1;

	private int _groupLootSpawnedAmount;

	public int GroupLootSpawnedAmount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsGroupLootLimitReached => false;

	public LocationBuildingGroupLootDescription Description { get; }

	public BuildingGroupLootModel(LocationBuildingGroupLootDescription description)
	{
	}

	public void Reset()
	{
	}
}
