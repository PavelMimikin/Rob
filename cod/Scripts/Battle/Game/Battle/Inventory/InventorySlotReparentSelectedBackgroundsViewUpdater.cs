using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Models.Models.InventoryModel;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventorySlotReparentSelectedBackgroundsViewUpdater : UpdaterPoolItem, IUpdater
	{
		private InventorySelectedModel _inventorySelectedModel;

		private IComponentInstantiateContent<InventorySelectedView> _pool;

		private IItemMoveContext _itemMoveContext;

		private IInventoryModel _inventoryModel;

		private RectTransform _progressParent;

		private Transform _parentView;

		private IDisposableContent<InventorySelectedView> _selectedView;

		private bool _isVisible;

		public InventorySlotReparentSelectedBackgroundsViewUpdater Init(BattleModel battleModel, BattleScreenContent battleScreenContent, IItemMoveContext itemMoveContext, IInventoryModel inventoryModel, RectTransform progressParent, Transform parentView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private IInventoryModel GetInventory(IItemMoveContext itemMoveContext)
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}
