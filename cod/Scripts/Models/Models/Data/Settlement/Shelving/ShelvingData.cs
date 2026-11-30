using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Shelving
{
	public class ShelvingData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryData _003CCargoInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachEntityData _003CBreachData_003Ek__BackingField;

		public IPrimitiveData<bool> IsOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsOpened_003Ek__BackingField;
			}
		}

		public CargoInventoryData CargoInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventory_003Ek__BackingField;
			}
		}

		public BreachEntityData BreachData
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachData_003Ek__BackingField;
			}
		}

		public ShelvingData(DatabaseShelvingData data)
		{
		}
	}
}
