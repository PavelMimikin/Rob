using System.Collections.Generic;
using Models.Data.Settlement.MoneyWorkbench;
using Models.Models.PrimitiveModel;
using Models.References.MoneyWorkbench;

namespace Models.Models.MoneyWorkbenchUpgrades;

public class MoneyWorkbenchUpgradesModel
{
	public IReadOnlyDictionary<MoneyWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription>> SpeedupSlots { get; }

	public MoneyWorkbenchUpgradesModel(MoneyWorkbenchUpgradesData data)
	{
	}
}
