using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.References.CargoChargeWorkbench;

namespace Models.Models.CargoChargeWorkbenchUpgrades
{
	public class CargoChargeWorkbenchUpgradesModel
	{
		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, CargoChargeWorkbenchSpeedupUpgradeModel> _003CSpeedup_003Ek__BackingField;

		public ReadOnly.Dictionary<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, CargoChargeWorkbenchSpeedupUpgradeModel> Speedup
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedup_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchUpgradesModel(CargoChargeWorkbenchDescription description, CargoChargeWorkbenchUpgradesData data)
		{
		}
	}
}
