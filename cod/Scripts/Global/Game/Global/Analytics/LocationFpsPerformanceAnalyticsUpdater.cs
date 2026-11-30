using System;
using Analytics.Providers;
using Core.Updater;
using UnityEngine;

namespace Game.Global.Analytics
{
	public class LocationFpsPerformanceAnalyticsUpdater : IUpdater
	{
		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly PerformanceMonitoringModel _model;

		private readonly float _aggregateWindowSeconds;

		private PerformanceMonitoringSceneInfo _lastScene;

		private int _totalFrames;

		private float _totalTime;

		public LocationFpsPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, TimeSpan aggregateWindow)
		{
		}

		public void Update()
		{
		}

		private void Reset()
		{
		}

		private void SendEvent(Vector3 point)
		{
		}
	}
}
