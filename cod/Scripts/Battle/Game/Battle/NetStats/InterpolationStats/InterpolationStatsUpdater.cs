using ClientCore.Time;
using Core.Updater;
using Framework.Core.Now;

namespace Game.Battle.NetStats.InterpolationStats
{
	public class InterpolationStatsUpdater : IUpdater
	{
		private readonly InterpolationStatsModel _model;

		private readonly TimeModel _time;

		private readonly INow _simulatedNow;

		public InterpolationStatsUpdater(InterpolationStatsModel model, TimeModel time)
		{
		}

		public void Update()
		{
		}
	}
}
