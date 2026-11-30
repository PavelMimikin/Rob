using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.Inventory;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public static class BattleItemStatsRules
	{
		private static List<object> _args;

		public static void UpdateStatsStrings(InventoryItemTypeViewDescription itemTypeViewDescription, [TupleElementNames(new string[] { "StatName", "StatValue", "Enabled" })] List<ValueTuple<string, string, bool>> itemStatsStrings, InventoryItemDescription item, InventoryCellsSizeDescription cellsSizeDescription, BattleScreenContent content)
		{
		}
	}
}
