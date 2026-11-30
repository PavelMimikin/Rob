using Content;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using UnityEngine;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourceNotificationUpdater : IUpdater
	{
		private readonly IUpdater _addUpdater;

		private readonly IUpdater _moveUpdater;

		private readonly IUpdater _removeUpdater;

		public ResourceNotificationUpdater(BattleModel battleModel, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<ResourceNotificationView> viewContent, Transform container, ResourceNotificationViewDescription viewDescription, IRegisterDisposable registerDisposable, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
