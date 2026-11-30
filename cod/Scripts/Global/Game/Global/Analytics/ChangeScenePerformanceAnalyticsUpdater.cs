using Analytics.Providers;
using Core.Updater;

namespace Game.Global.Analytics
{
	public class ChangeScenePerformanceAnalyticsUpdater : IUpdater
	{
		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly PerformanceMonitoringModel _model;

		private PerformanceMonitoringSceneInfo _lastScene;

		private PerformanceMonitoringSceneInfo _startedScene;

		public ChangeScenePerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model)
		{
		}

		public void Update()
		{
		}

		private void SendStartEvent(string fromId, string toId)
		{
		}

		private void SendEvent(string fromId, string toId, int loadTime)
		{
		}
	}
}
