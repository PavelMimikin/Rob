using System;
using Framework.Replication.Enum;
using Models.References.CryptoFarm;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CryptoWorkbench;

public static class CryptoWorkbenchSpeedupUpgradeDescriptions
{
	private static readonly Enum<CryptoWorkbenchSpeedupUpgradeDescription> _enum;

	public static ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeDescription> Enum => null;

	public static CryptoWorkbenchSpeedupUpgradeDescription SpeedupUpgrade1 { get; }

	private static CryptoWorkbenchSpeedupUpgradeDescription New(string id, float speedupModifier, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
