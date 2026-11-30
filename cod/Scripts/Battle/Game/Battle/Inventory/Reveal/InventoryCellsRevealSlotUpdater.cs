using Content.ContentWrappers;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Reveal.Views;
using Game.Common;
using Game.Global.Inventory;
using Game.Global.Inventory.Reveal.Models;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory.Reveal
{
	internal class InventoryCellsRevealSlotUpdater : UpdaterPoolItem, IUpdater
	{
		private enum RevealState
		{
			Close = 0,
			Scan = 1,
			Preview = 2,
			Open = 3
		}

		private IRevealContainerModel _model;

		private InventoryRevealViewDescriptions _viewDescriptions;

		private ScrolledCellsUiView _inventoryView;

		private GameObject _uiSoundObject;

		private PooledLoadedComponentContent<InventoryCellsRevealView> _templateContent;

		private IInventoryItemMoveContext _context;

		private IInventoryItemModel _inventorySlotModel;

		private int _slotIndex;

		private InventoryCellsSizeDescription _inventoryCellsSizeDescription;

		private InventoryItemViewDescriptions _inventoryItemViewDescriptions;

		private IDisposableContent<InventoryCellsRevealView> _content;

		private InventoryItemDescription _currentItem;

		private RevealState _state;

		private float _scanDuration;

		private float? _shineDuration;

		private float? _iconRevealDuration;

		private float _scanEndTime;

		private float _shineEndTime;

		private float _iconRevealEndTime;

		public InventoryCellsRevealSlotUpdater Init(IRevealContainerModel model, IInventoryItemMoveContext context, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InventoryScreenContent inventoryScreenContent, ScrolledCellsUiView inventoryView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void CreateView()
		{
		}

		private void SetCorrectSize(InventoryCellsRevealView item)
		{
		}

		private bool CheckOpenState()
		{
			return false;
		}

		private bool CheckCurrentItemChanged()
		{
			return false;
		}

		private void ResetViewContent()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
