using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global;
using Game.Locations;
using Game.Targets;
using Models.Models.AccessEntity;
using Models.References.Building;

namespace Game.Battle.EntityModel.AccessEntity
{
	public class AccessEntityViewUpdater : IStoppedUpdater
	{
		private readonly IStoppedUpdater _animationUpdater;

		private readonly AccessEntityProgressMarkerUpdater _progressMarkerUpdater;

		private readonly AccessEntityNotificationUpdater _notificationUpdater;

		private readonly AccessEntityTargetHintUpdater _targetHintUpdater;

		public AccessEntityViewUpdater(AccessEntityModel accessEntityModel, LocationBuildingDescription building, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
