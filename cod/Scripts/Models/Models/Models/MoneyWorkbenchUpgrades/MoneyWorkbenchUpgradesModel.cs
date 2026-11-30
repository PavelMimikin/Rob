using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.MoneyWorkbench;
using Models.Models.PrimitiveModel;
using Models.References.MoneyWorkbench;

namespace Models.Models.MoneyWorkbenchUpgrades
{
	public class MoneyWorkbenchUpgradesModel
	{
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription>> _003CSpeedupSlots_003Ek__BackingField;

		public IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription>> SpeedupSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupSlots_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchUpgradesModel(MoneyWorkbenchUpgradesData data)
		{
		}
	}
}
