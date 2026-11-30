using System;
using Analytics.Providers;
using Core.Updater;

namespace Game.Global.Analytics
{
	public class AnalyticsBatchSendUpdater : IUpdater
	{
		private readonly IFluentAnalyticsBatchProvider _batchProvider;

		private readonly float _sendDelay;

		private int _pendingRequestsCount;

		private float _nextSendTime;

		public AnalyticsBatchSendUpdater(IFluentAnalyticsBatchProvider batchProvider, TimeSpan sendDelay)
		{
		}

		public void Update()
		{
		}
	}
}
