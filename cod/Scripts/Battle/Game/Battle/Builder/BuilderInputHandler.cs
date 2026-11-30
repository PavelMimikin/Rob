using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Shared.Models;

namespace Game.Battle.Builder
{
	public class BuilderInputHandler : UpdaterPoolItem, IUpdater
	{
		private IUpdater _updater;

		public BuilderInputHandler Init(BattleModel battleModel, PersonalNotificationModel personalNotificationModel, BuilderDialogView uiView, BuilderSlotsModel builderSlotsModel, NotificationError notificationError, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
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
