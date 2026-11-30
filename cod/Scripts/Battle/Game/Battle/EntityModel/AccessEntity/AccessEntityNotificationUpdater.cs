using Core.Updater;
using Game.Battle.GrandHeist;
using Game.Shared.Models;
using Models.Models.AccessEntity;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityNotificationUpdater : IUpdater
	{
		private readonly AccessEntityModel _accessEntityModel;

		private readonly BattleModel _battleModel;

		private readonly GrandHeistViewDescriptions _grandHeistViewDescriptions;

		private readonly GlobalNotificationModel _globalNotificationModel;

		private bool _wasChecked;

		public AccessEntityNotificationUpdater(AccessEntityModel accessEntityModel, GlobalNotificationModel globalNotificationModel, BattleModel battleModel, GrandHeistViewDescriptions grandHeistViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
