using Core.Updater;
using Game.Global;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class UnsetInventoryInputUpdater : IUpdater
	{
		private readonly InventoryDragAndDropModel _dragAndDropModel;

		private readonly RectTransform _inventoryBorder;

		private readonly UnsetItemMoveModel _unsetItemMoveModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Camera _uiCamera;

		private bool _isDragStarted;

		public UnsetInventoryInputUpdater(GlobalModel globalModel, BattleModel battleModel, RectTransform inventoryBorder, LocalizationKeys localizationKeys, Camera uiCamera)
		{
		}

		public void Update()
		{
		}

		private bool ContainsPosition(RectTransform rectTransform, Vector3 point)
		{
			return false;
		}
	}
}
