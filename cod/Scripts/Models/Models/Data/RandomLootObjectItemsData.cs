using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.Building;

namespace Models.Data
{
	public class RandomLootObjectItemsData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsFilled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingsRandomLootObjectItemsData _003CBuildings_003Ek__BackingField;

		public IPrimitiveData<bool> IsFilled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsFilled_003Ek__BackingField;
			}
		}

		public BuildingsRandomLootObjectItemsData Buildings
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildings_003Ek__BackingField;
			}
		}

		public RandomLootObjectItemsData(ReadOnlyEnum<LocationBuildingDescription> buildings)
		{
		}
	}
}
