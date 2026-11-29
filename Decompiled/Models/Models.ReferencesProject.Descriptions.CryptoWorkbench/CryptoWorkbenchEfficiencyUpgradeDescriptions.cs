using System;
using Framework.Replication.Enum;
using Models.References.CryptoFarm;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CryptoWorkbench;

public static class CryptoWorkbenchEfficiencyUpgradeDescriptions
{
	private static readonly Enum<CryptoWorkbenchEfficiencyUpgradeDescription> _enum;

	public static ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeDescription> Enum => null;

	public static CryptoWorkbenchEfficiencyUpgradeDescription Cooling1 { get; }

	private static CryptoWorkbenchEfficiencyUpgradeDescription New(string id, float resourceModifier, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
