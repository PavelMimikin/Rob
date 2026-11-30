using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Analytics.Providers;
using Framework.Core.Now;

namespace Game.Global.Analytics
{
	public class AnalyticsProviders : IDisposable
	{
		private const string _jsonMediaType = "application/json";

		[CompilerGenerated]
		private readonly IFluentAnalyticsProvider _003CPerformanceProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsBatchProvider _003CPerformanceBatchProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsBatchProvider _003CGameBatchProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsBatchProvider _003CNetworkBatchProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IFluentAnalyticsProvider _003CClientEventsProvider_003Ek__BackingField;

		public IFluentAnalyticsProvider PerformanceProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsBatchProvider PerformanceBatchProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceBatchProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsBatchProvider GameBatchProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CGameBatchProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsBatchProvider NetworkBatchProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CNetworkBatchProvider_003Ek__BackingField;
			}
		}

		public IFluentAnalyticsProvider ClientEventsProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CClientEventsProvider_003Ek__BackingField;
			}
		}

		public AnalyticsProviders(INow now, IReadOnlyList<string> fluentAddresses, string fluentToken)
		{
		}

		public void Dispose()
		{
		}
	}
}
