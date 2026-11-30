using Core.Pool;
using Core.Updater;
using Models.Models.InventorySlotModel;
using UnityEngine.UI;

namespace Game.Battle.Inventory
{
	public class ScrollableItemsSlotUpdater : UpdaterPoolItem, IUpdater
	{
		private ScrollableItemsModel _scrollableItemsModel;

		private ScrollRect _scrollRect;

		private IItemMoveContext _itemMoveContext;

		private IInventorySlotModel _slotModel;

		private float _scrollSector;

		private bool _isEmpty;

		public ScrollableItemsSlotUpdater Init(BattleModel battleModel, ScrollRect scrollRect, IItemMoveContext itemMoveContext, IInventorySlotModel slotModel, float scrollSector)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
