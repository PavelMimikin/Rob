using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.TraderInventory;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;
using Models.References;

namespace Game.Battle.Laptop.ShopBuy
{
	public class TraderCategoryCellBackgroundUpdater : IUpdater
	{
		private readonly TraderShowcaseView _showcaseView;

		private readonly LaptopDialogModel _dialogModel;

		private readonly TraderInventoryModel _inventoryModel;

		private readonly BattleModeDescription _battleMode;

		private readonly LaptopViewDescriptions _laptopViewDescriptions;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly RealmVersion _realmVersion;

		[TupleElementNames(new string[] { "filter", "subFilter" })]
		private ValueTuple<int, int> _selectedFilter;

		public TraderCategoryCellBackgroundUpdater(LaptopDialogView view, LaptopDialogModel dialogModel, TraderInventoryModel inventoryModel, BattleModeDescription battleMode, LaptopViewDescriptions laptopViewDescriptions, RegionUserSettlementModel settlementModel, RealmVersion realmVersion)
		{
		}

		public void Update()
		{
		}

		private void ReInitialize()
		{
		}
	}
}
