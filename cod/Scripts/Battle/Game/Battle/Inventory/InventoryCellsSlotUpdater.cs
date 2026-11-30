using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Common;
using Game.Shared.Models.Screens;
using Models.Models.InventoryModel;
using Models.Models.InventorySlotModel;
using Models.References.Inventory;

namespace Game.Battle.Inventory
{
	public class InventoryCellsSlotUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly InventorySlotDescription _description;

		private readonly List<IUpdater> _countOrAmmoUpdater;

		private readonly List<IUpdater> _durabilityUpdater;

		private BattleModel _battleModel;

		private InventoryScreenContent _inventoryScreenContent;

		private BattleScreenContent _battleScreenContent;

		private DraggableItemsModel _draggableItemsModel;

		private ClickableItemsModel _clickableItemsModel;

		private GlobalScreenContent _globalScreenContent;

		private IBattleEntitiesModel _battleEntitiesModel;

		private UpdaterPool _updaterPool;

		private IUpdater _iconUpdater;

		private IUpdater _costUpdater;

		private IUpdater _blockedUpdater;

		private IUpdater _cumulativeUpdater;

		private IUpdater _progressViewUpdater;

		private IUpdater _selectedViewUpdater;

		private IUpdater _rareViewUpdater;

		private IUpdater _highlightedItemUpdater;

		private IUpdater _inventoryCellNeedShowArmorBarStateUpdater;

		private IUpdater _inventoryCellArmorBarUpdater;

		private IUpdater _collectionUpdater;

		private IUpdater _inventoryRestrictedShadowUpdater;

		private IUpdater _dirtyCashIncomeUpdater;

		private IUpdater _cooldownUpdater;

		private IUpdater _scrollToInventorySlotUpdater;

		private IUpdater _traderNewNotificationUpdater;

		private int _inventoryEntityId;

		private ScrolledCellsUiView _view;

		private InventoryCellsSizeDescription _inventoryDescription;

		private CurrentInventoryModel _currentInventoryModel;

		private IItemMoveContext _itemMoveContext;

		private IInventoryModel _inventory;

		private IInventorySlotModel _slotModel;

		private InventoryItemDescription _currentItem;

		private IDisposableContent<InventoryCellsItemView> _disposableContent;

		private PlayerEntityModel _player;

		private IScreenModel _screenModel;

		private RegisterDisposable _disposable;

		private RegisterDisposable _slotDisposable;

		private bool _init;

		public InventoryCellsSlotUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, UpdaterPool updaterPool, ScrolledCellsUiView view, IInventoryItemMoveContext itemMoveContext, CurrentInventoryModel currentInventoryModel, int inventoryEntityId, IScreenModel screenModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SetEmptyState()
		{
		}

		private void SetFilledState()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
