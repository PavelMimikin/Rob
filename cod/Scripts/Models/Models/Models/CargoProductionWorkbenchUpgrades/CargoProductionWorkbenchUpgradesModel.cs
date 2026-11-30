using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Models.PrimitiveModel;
using Models.References.CargoProductionWorkbench;

namespace Models.Models.CargoProductionWorkbenchUpgrades
{
	public class CargoProductionWorkbenchUpgradesModel
	{
		private readonly Dictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription>> _resultWeights;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription>> _003CResultWeights_003Ek__BackingField;

		public ReadOnly.Dictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveModel<CargoProductionWorkbenchResultWeightsUpgradeDescription>> ResultWeights
		{
			[CompilerGenerated]
			get
			{
				return _003CResultWeights_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchUpgradesModel(CargoProductionWorkbenchDescription description, CargoProductionWorkbenchUpgradesData data)
		{
		}
	}
}
