using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeInterpolationTicksUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDrawTsModel _drawTsModel;

		private TimeModel _time;

		private TimelineSnapshotsData<GrenadeTimelineData> _snapshots;

		private TimelineExtrapolationsData<GrenadeTimelineData> _extrapolations;

		public GrenadeInterpolationTicksUpdater Init(GrenadeDrawTsModel drawTsModel, TimeModel time, TimelineSnapshotsData<GrenadeTimelineData> snapshots, TimelineExtrapolationsData<GrenadeTimelineData> extrapolations)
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
