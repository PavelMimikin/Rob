using System.Collections.Generic;
using Analytics.Providers;
using Core.Updater;
using UnityEngine;

namespace Game.Global.Analytics
{
	public class SpawnFpsPerformanceAnalyticsUpdater : IUpdater
	{
		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly PerformanceMonitoringModel _model;

		private readonly int _framesCountSendEvent;

		private readonly List<float> _frames;

		private PerformanceMonitoringSceneInfo _lastScene;

		private bool _eventSent;

		public SpawnFpsPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, int framesCountSendEvent)
		{
		}

		public void Update()
		{
		}

		private void SendEvent(Vector3 point)
		{
		}
	}
}
