using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory;
using Game.Common;
using Game.Global;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Laptop.ShopBuy
{
	public class TraderCardSlotUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		private BattleModel _battleModel;

		private GlobalModel _globalModel;

		private BattleScreenContent _battleScreenContent;

		private GlobalScreenContent _globalScreenContent;

		private InventoryScreenContent _inventoryScreenContent;

		private UpdaterPool _updaterPool;

		private DraggableItemsModel _draggableItemsModel;

		private ClickableItemsModel _clickableItemsModel;

		private LaptopDialogModel _dialogModel;

		private TraderShowcaseView _view;

		private TraderItemMoveContext _itemMoveContext;

		private IInventorySlotModel _slotModel;

		private int _inventoryEntityId;

		private IDisposableContent<TraderCardView> _cardContent;

		private InventoryItemDescription _currentItem;

		private RegisterDisposable _itemDisposable;

		private bool _wasInventoryLoaded;

		public TraderCardSlotUpdater Init(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, TraderShowcaseView view, TraderItemMoveContext itemMoveContext, int inventoryEntityId)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void ClearItem()
		{
		}

		private void SetItem()
		{
		}

		private void AddCompositeViews(TraderCardView card)
		{
		}

		private int GetTierGroupIndex()
		{
			return 0;
		}

		void IUpdater.Update()
		{
		}
	}
}
