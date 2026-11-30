using Analytics.Providers;
using Core.Updater;
using Unity.Profiling;

namespace Game.Global.Analytics
{
	public class SpawnMemoryPerformanceAnalyticsUpdater : IUpdater
	{
		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly PerformanceMonitoringModel _model;

		private readonly int _framesCountSendEvent;

		private PerformanceMonitoringSceneInfo _lastScene;

		private bool _eventSent;

		private int _framesCounter;

		private ProfilerRecorder _totalMemoryRecorder;

		public SpawnMemoryPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, int framesCountSendEvent)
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
