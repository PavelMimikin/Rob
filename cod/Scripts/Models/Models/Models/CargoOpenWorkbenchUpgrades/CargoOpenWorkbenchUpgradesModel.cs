using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.PrimitiveModel;
using Models.References.CargoOpenWorkbench;

namespace Models.Models.CargoOpenWorkbenchUpgrades
{
	public class CargoOpenWorkbenchUpgradesModel
	{
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> _003CAdditionalSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription>> _003CSpeedupSlots_003Ek__BackingField;

		public IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlots_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<CargoOpenWorkbenchSpeedupUpgradeDescription>> SpeedupSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupSlots_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchUpgradesModel(CargoOpenWorkbenchDescription description, CargoOpenWorkbenchUpgradesData data)
		{
		}
	}
}
