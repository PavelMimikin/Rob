using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CargoChargeWorkbench;

namespace Models.Data.Settlement.CargoChargeWorkbench
{
	public class CargoChargeWorkbenchData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoChargeWorkbenchDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryData _003CCargoInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastUpdateTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoChargeWorkbenchUpgradesData _003CUpgrades_003Ek__BackingField;

		public IPrimitiveData<CargoChargeWorkbenchDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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

		public IPrimitiveData<long> LastUpdateTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastUpdateTs_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchUpgradesData Upgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgrades_003Ek__BackingField;
			}
		}
	}
}
