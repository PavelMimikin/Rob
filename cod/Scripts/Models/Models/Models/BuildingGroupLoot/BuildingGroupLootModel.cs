using System.Runtime.CompilerServices;
using Models.References.Container;

namespace Models.Models.BuildingGroupLoot
{
	public class BuildingGroupLootModel
	{
		private const int _limit = 1;

		private int _groupLootSpawnedAmount;

		[CompilerGenerated]
		private readonly LocationBuildingGroupLootDescription _003CDescription_003Ek__BackingField;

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

		public bool IsGroupLootLimitReached
		{
			get
			{
				return false;
			}
		}

		public LocationBuildingGroupLootDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public BuildingGroupLootModel(LocationBuildingGroupLootDescription description)
		{
		}

		public void Reset()
		{
		}
	}
}
