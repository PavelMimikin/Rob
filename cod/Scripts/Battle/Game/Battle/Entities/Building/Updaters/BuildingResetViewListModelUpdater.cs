using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.BreakableEffect.Models;
using Models.Models.BuildingResetTime;
using Models.References.Building;

namespace Game.Battle.Entities.Building.Updaters
{
	public class BuildingResetViewListModelUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private BuildingResetTimeModel _resetTimeModel;

		private LocationBuildingDescription _description;

		private TimeModel _timeModel;

		private ResetBuildingsListModel _resetBuildingsListModel;

		private long _lastResetTimeTs;

		public BuildingResetViewListModelUpdater Init(BuildingResetTimeModel resetTimeModel, LocationBuildingDescription description, ResetBuildingsListModel resetBuildingsListModel, TimeModel timeModel)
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

		void IStoppedUpdater.Update()
		{
		}
	}
}
