using System;
using Analytics.Providers;
using Core.Updater;

namespace Game.Global.Analytics
{
	public class WwisePerformanceAnalyticsUpdater : IUpdater
	{
		private readonly PerformanceMonitoringModel _model;

		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly float _aggregateWindowSeconds;

		private readonly AkResourceMonitorDataSummary _summary;

		private PerformanceMonitoringSceneInfo _sceneInfo;

		private bool _isMonitoringStarted;

		private int _samples;

		private float _totalTime;

		private float _sumTotalCpu;

		private float _maxTotalCpu;

		private float _sumPluginCpu;

		private float _maxPluginCpu;

		private long _sumPhysicalVoices;

		private uint _maxPhysicalVoices;

		private long _sumVirtualVoices;

		private uint _maxVirtualVoices;

		private long _sumTotalVoices;

		private uint _maxTotalVoices;

		private long _sumActiveEvents;

		private uint _maxActiveEvents;

		public WwisePerformanceAnalyticsUpdater(PerformanceMonitoringModel model, IFluentAnalyticsProvider analyticsProvider, TimeSpan aggregateWindow)
		{
		}

		public void Update()
		{
		}

		private void UpdateSummary()
		{
		}

		private void FlushEvent()
		{
		}

		private void ResetSummary()
		{
		}
	}
}
