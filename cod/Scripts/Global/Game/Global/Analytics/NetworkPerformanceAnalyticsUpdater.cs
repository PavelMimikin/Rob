using System;
using System.Collections.Generic;
using Analytics.Providers;
using Core.Updater;
using Framework.Core.Now;
using GameStates;
using Models.Models.UserRegion;
using Network.Connection;

namespace Game.Global.Analytics
{
	public class NetworkPerformanceAnalyticsUpdater : IUpdater
	{
		private static readonly float[] _rttPercentiles;

		private readonly IFluentAnalyticsProvider _analyticsProvider;

		private readonly PerformanceMonitoringModel _model;

		private readonly UserRegionModel _userRegionModel;

		private readonly INow _now;

		private readonly IRoomConnection _connection;

		private readonly RoomConnectionInfo _connectionInfo;

		private readonly long _aggregateWindow;

		private readonly long _sampleInterval;

		private readonly List<int> _rttSamples;

		private bool _isConnected;

		private long _windowStartTs;

		private long _nextSampleTs;

		private string _location;

		private int _startPacketsSent;

		private int _startPacketsLost;

		public NetworkPerformanceAnalyticsUpdater(IFluentAnalyticsProvider analyticsProvider, PerformanceMonitoringModel model, UserRegionModel userRegionModel, INow now, IRoomConnection connection, RoomConnectionInfo connectionInfo, TimeSpan aggregateWindow, TimeSpan sampleInterval)
		{
		}

		public void Update()
		{
		}

		private void Reset(long now)
		{
		}

		private void SendEvent()
		{
		}
	}
}
