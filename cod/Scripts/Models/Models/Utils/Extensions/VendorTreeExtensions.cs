using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Inventory.InventoryItemsSearch;
using Models.Models.BattleCharacter;
using Models.Models.Plot;
using Models.Models.Realm;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References;
using Models.References.Inventory;
using Models.References.Realm;
using Models.References.VendorTree;

namespace Models.Utils.Extensions
{
	public static class VendorTreeExtensions
	{
		public static bool TryGetNodeByItem(InventoryItemDescription item, RealmVersion realmVersion, out VendorTreeNodeDescription node)
		{
			node = null;
			return false;
		}

		public static bool IsNodeUnlocked(VendorTreeNodeDescription node, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes)
		{
			return false;
		}

		public static bool CheckCoins(BattleCharacterModel battleCharacterModel, VendorTreeNodeParams nodeParams)
		{
			return false;
		}

		public static bool HasImprisonmentYearsRequirement(VendorTreeNodeParams nodeParams)
		{
			return false;
		}

		public static bool CheckImprisonmentYears(BattleCharacterModel battleCharacterModel, VendorTreeNodeParams nodeParams)
		{
			return false;
		}

		public static bool CheckTierRequirement(SectorDescription selfSector, VendorTreeNodeParams nodeParams, RealmVersion realmVersion)
		{
			return false;
		}

		public static bool IsUnlockAvailableByCharacter(BattleCharacterModel battleCharacterModel)
		{
			return false;
		}

		public static bool IsAvailableOnLocation(BattleModeDescription battleMode)
		{
			return false;
		}

		public static bool CanUnlockByCharacterPosition(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel)
		{
			return false;
		}

		public static bool CanUnlockServer(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel, InventoryItemsSearchSources itemsPriceSearchSources, InventoryItemsSearchResult itemsPriceSearchResult, out VendorTreeNodeParams nodeParams)
		{
			nodeParams = null;
			return false;
		}

		public static bool CanUnlockClient(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel, ReadOnly.Dictionary<InventoryItemDescription, int> lockedNodesPriceItemsCount, int dirtyCashInWorkbench)
		{
			return false;
		}

		public static bool CheckItemsPrice(ReadOnly.Dictionary<InventoryItemDescription, int> lockedNodesPriceItemsCount, int dirtyCashInWorkbench, VendorTreeNodeParams nodeParams)
		{
			return false;
		}

		public static int GetItemCount(ReadOnly.Dictionary<InventoryItemDescription, int> lockedNodesPriceItemsCount, int dirtyCashInWorkbench, InventoryItemDescription item)
		{
			return 0;
		}

		public static int GetCashPrice(VendorTreeNodeParams nodeParams)
		{
			return 0;
		}

		public static bool TryCanUnlockCommon(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel, out VendorTreeNodeParams nodeParams)
		{
			nodeParams = null;
			return false;
		}

		public static bool IsUnlockAvailable(BattleModeDescription battleMode, BattleCharacterModel battleCharacterModel, PlotModel selfPlotModel)
		{
			return false;
		}

		public static void CollectLockedNodesPriceItems(BattleCharacterModel battleCharacterModel, RealmVersion realmVersion, HashSet<InventoryItemDescription> result)
		{
		}

		public static bool IsVendorTreeLockedByRaid(long now, PlotModel plotModel)
		{
			return false;
		}
	}
}
