using ClientCore.Time;
using Core.Updater;
using Game.Global;
using Models.Models.Hits;

namespace Game.Battle.EntityModel.Player
{
	public class HitsCacheModelUpdater : IUpdater
	{
		private readonly DisconnectInfoModel _disconnectInfoModel;

		private readonly TimeModel _time;

		private readonly HitsCacheModel _hitsCacheModel;

		private readonly HitsModel _hitsModel;

		private long _lastTs;

		public HitsCacheModelUpdater(DisconnectInfoModel disconnectInfoModel, TimeModel time, HitsCacheModel hitsCacheModel, HitsModel hitsModel)
		{
		}

		public void Update()
		{
		}
	}
}
