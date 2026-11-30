using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Models.Data.Settlement.Shelving
{
	public class DatabaseShelvingData : CompositeData
	{
		[CompilerGenerated]
		private readonly CargoInventoryData _003CCargoInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachEntityData _003CBreachData_003Ek__BackingField;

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
	}
}
