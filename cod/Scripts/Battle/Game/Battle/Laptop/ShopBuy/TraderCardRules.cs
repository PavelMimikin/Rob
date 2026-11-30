using Framework.Core.Collections;
using Game.Battle.DirtyCash;
using Game.Battle.Inventory;
using Game.Global;
using Models.Models.Realm;
using Models.References;
using Models.References.Inventory;
using Models.References.Realm;
using Models.References.VendorTree;

namespace Game.Battle.Laptop.ShopBuy
{
	public static class TraderCardRules
	{
		private static readonly ReadOnly.Dictionary<InventoryItemDescription, int> _noPriceItems;

		public static TraderCardState GetState(TraderItemMoveContext context, GlobalModel globalModel, BattleModel battleModel)
		{
			return TraderCardState.Purchasable;
		}

		public static bool CanUnlock(VendorTreeNodeDescription node, RealmVersion realmVersion, BattleModeDescription battleMode, SectorDescription selfSector, IBattleEntitiesModel battleEntitiesModel, long now)
		{
			return false;
		}

		private static bool IsCashOnlyPrice(VendorTreeNodeParams nodeParams)
		{
			return false;
		}

		public static bool HasEnoughPrice(VendorTreeNodeDescription node, RealmVersion realmVersion, DirtyCashModel dirtyCashModel)
		{
			return false;
		}

		public static int GetUnlockCashPrice(VendorTreeNodeDescription node, RealmVersion realmVersion)
		{
			return 0;
		}
	}
}
