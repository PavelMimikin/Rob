using Content;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Inventory;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourceNotificationsAddUpdater : IUpdater
	{
		private readonly ResourceNotificationsViewModel _viewsModel;

		private readonly ResourceNotificationModel _resourceNotificationModel;

		private readonly BattleUISoundModel _soundModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IComponentInstantiateContent<ResourceNotificationView> _viewContent;

		private readonly Transform _container;

		private readonly ResourceNotificationViewDescription _viewDescription;

		private readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions;

		private readonly INow _now;

		private long _waitSpawnEndTs;

		public ResourceNotificationsAddUpdater(ResourceNotificationsViewModel viewsModel, BattleModel battleModel, IComponentInstantiateContent<ResourceNotificationView> viewContent, Transform container, ResourceNotificationViewDescription viewDescription, GlobalScreenContent globalScreenContent, INow now)
		{
		}

		public void Update()
		{
		}

		private Vector3 GetNextViewPosition()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
