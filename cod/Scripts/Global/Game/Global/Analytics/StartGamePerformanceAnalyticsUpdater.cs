using Analytics.Providers;
using Core.Updater;

namespace Game.Global.Analytics
{
	public class StartGamePerformanceAnalyticsUpdater : IUpdater
	{
		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly PerformanceMonitoringModel _model;

		private bool _eventSent;

		public StartGamePerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model)
		{
		}

		public void Update()
		{
		}

		private void SendEvent()
		{
		}
	}
}
