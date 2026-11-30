using Core.Pool;
using Core.Updater;
using Game.Battle.Inventory.Progress;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventorySlotReparentProgressBackgroundsViewUpdater : UpdaterPoolItem, IUpdater
	{
		private InventoryProgressItemModel _inventoryProgressItemModel;

		private IItemMoveContext _itemMoveContext;

		private InventoryProgressView _progressView;

		private RectTransform _progressParent;

		private Transform _parentView;

		private RectTransform _rectTransform;

		private bool _isVisible;

		public InventorySlotReparentProgressBackgroundsViewUpdater Init(BattleModel battleModel, IItemMoveContext itemMoveContext, InventoryProgressView progressView, RectTransform progressParent, PointerButtonView pointerButtonView, Transform parentView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void ReleaseProgressBg()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
