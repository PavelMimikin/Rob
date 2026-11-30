using Core.Pool;
using Core.Updater;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Inventory
{
	public class ScrollToInventorySlotUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleModel _battleModel;

		private IInventoryItemModel _model;

		private RectTransform _viewRectTransform;

		private ScrollRect _scrollRect;

		private RectTransform _viewportRect;

		private int _inventoryEntityId;

		private InventoryItemDescription _currentDescription;

		private BlockedEntitiesModel _blockedEntitiesModel;

		private bool _init;

		public ScrollToInventorySlotUpdater Init(BattleModel battleModel, IInventoryItemModel model, RectTransform viewRectTransform, ScrollRect scrollRect, RectTransform scrollViewport, int inventoryEntityId, bool init)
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
