using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Game.Shared.Models;
using Models.Models.BuildingResetTime;
using Models.References.Building;

namespace Game.Battle.Entities.Building.Updaters
{
	public class BuildingResetNotificationUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private const long _time = 15L;

		private const long _period = 5L;

		private const int _serverSecondsToClient = 1000;

		private BuildingResetTimeModel _resetTimeModel;

		private LocationBuildingDescription _description;

		private IBattleEntitiesModel _battleEntitiesModel;

		private PersonalNotificationModel _personalNotificationModel;

		private TimeModel _timeModel;

		private BattleScreenContent _battleScreenContent;

		private long _lastTs;

		private long _previousRestTime;

		public BuildingResetNotificationUpdater Init(BuildingResetTimeModel resetTimeModel, LocationBuildingDescription description, IBattleEntitiesModel battleEntitiesModel, PersonalNotificationModel personalNotificationModel, TimeModel timeModel, BattleScreenContent battleScreenContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		private bool GetIsRobberInsideBuilding(long restTime)
		{
			return false;
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
