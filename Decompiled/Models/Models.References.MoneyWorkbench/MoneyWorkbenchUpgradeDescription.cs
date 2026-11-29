using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MoneyWorkbench;

[BinarySerializable]
public class MoneyWorkbenchUpgradeDescription : MyEnumItem
{
	public MoneyWorkbenchSpeedupUpgradeDescription SpeedupDescription => null;

	public Func<MoneyWorkbenchSpeedupUpgradeDescription> SpeedupDescriptionFunc { get; }

	public MoneyWorkbenchUpgradeDescription(string id, int index, Func<MoneyWorkbenchSpeedupUpgradeDescription> speedupDescriptionFunc)
		: base(null, 0)
	{
	}
}
