using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Updater;
using Framework.Replication.Clock;
using Framework.Replication.DataObserver;
using Game.Battle.EntityModel.Player;
using Game.Battle.TraderInventory;
using Models.Models.BattleCharacter;
using Models.Models.Realm;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References.Inventory;
using Models.References.Location;
using Models.References.Realm;
using Models.References.Trader;

namespace Game.Battle.Laptop.ShopBuy
{
	public class TraderSlotsPackUpdater : IUpdater
	{
		private readonly TraderInventoryModel _inventoryModel;

		private readonly TraderInventoryDescription _traderInventoryDescription;

		private readonly LaptopDialogModel _dialogModel;

		[TupleElementNames(new string[] { "item", "index" })]
		private readonly List<ValueTuple<InventoryItemDescription, int>> _cache;

		[TupleElementNames(new string[] { "item", "index" })]
		private readonly List<ValueTuple<InventoryItemDescription, int>> _categoryItems;

		private readonly IDataObserver _observer;

		private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodesModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly LocationDescription _location;

		private readonly RealmVersion _realmVersion;

		private readonly ReplicationClock _replicationClock;

		private readonly TraderShowcaseView _showcaseView;

		[TupleElementNames(new string[] { "filter", "subFilter" })]
		private ValueTuple<int, int> _currentFilter;

		private int _imprisonmentYears;

		public TraderSlotsPackUpdater(TraderInventoryModel inventoryModel, LaptopDialogModel dialogModel, PlayerEntityModel player, IRegisterDisposable registerDisposable, LocationDescription location, RealmVersion realmVersion, TraderShowcaseView showcaseView)
		{
		}

		public void Update()
		{
		}

		private void RepackSlotsWithFilters()
		{
		}

		private int LastLine(int lastLine, TierDescription tier)
		{
			return 0;
		}

		private void RepackSlotsWithoutFilters()
		{
		}

		private void AddNewFilterCash()
		{
		}

		private bool IsLockedByImprisonmentYears(InventoryItemDescription item)
		{
			return false;
		}

		private int PackItemsToSlotsFromLine([TupleElementNames(new string[] { "item", "index" })] List<ValueTuple<InventoryItemDescription, int>> items, int startLine)
		{
			return 0;
		}
	}
}
