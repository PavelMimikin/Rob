using System.Collections.Generic;
using Game.Global.Inventory;
using Models.References.Inventory;

namespace Game.Battle.Inventory;

public static class BattleItemStatsRules
{
	private static List<object> _args;

	public static void UpdateStatsStrings(InventoryItemTypeViewDescription itemTypeViewDescription, List<(string StatName, string StatValue, bool Enabled)> itemStatsStrings, InventoryItemDescription item, InventoryCellsSizeDescription cellsSizeDescription, BattleScreenContent content)
	{
	}
}
