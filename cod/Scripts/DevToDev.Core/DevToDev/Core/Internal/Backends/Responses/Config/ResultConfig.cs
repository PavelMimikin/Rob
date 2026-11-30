using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Backends.Responses.Config
{
	internal sealed class ResultConfig : BaseConfig
	{
		[CompilerGenerated]
		private readonly long _003CTimeForRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCountForRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEventParamsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSessionTimeout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDevToDevIdTimeout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CServerTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAliveTimeout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCurrencyAggregationTimeout_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CNumberOfCurrencies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CUserCardKeysCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CUserCounting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CRawConfig_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CUserProperties_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExcludeEvents _003CExclude_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long? _003CReportMemorySize_003Ek__BackingField;

		public long TimeForRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CTimeForRequest_003Ek__BackingField;
			}
		}

		public int CountForRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CCountForRequest_003Ek__BackingField;
			}
		}

		public int EventParamsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CEventParamsCount_003Ek__BackingField;
			}
		}

		public long SessionTimeout
		{
			[CompilerGenerated]
			get
			{
				return _003CSessionTimeout_003Ek__BackingField;
			}
		}

		public long DevToDevIdTimeout
		{
			[CompilerGenerated]
			get
			{
				return _003CDevToDevIdTimeout_003Ek__BackingField;
			}
		}

		public long ServerTime
		{
			[CompilerGenerated]
			get
			{
				return _003CServerTime_003Ek__BackingField;
			}
		}

		public long AliveTimeout
		{
			[CompilerGenerated]
			get
			{
				return _003CAliveTimeout_003Ek__BackingField;
			}
		}

		public long CurrencyAggregationTimeout
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrencyAggregationTimeout_003Ek__BackingField;
			}
		}

		public long NumberOfCurrencies
		{
			[CompilerGenerated]
			get
			{
				return _003CNumberOfCurrencies_003Ek__BackingField;
			}
		}

		public long UserCardKeysCount
		{
			[CompilerGenerated]
			get
			{
				return _003CUserCardKeysCount_003Ek__BackingField;
			}
		}

		public bool UserCounting
		{
			[CompilerGenerated]
			get
			{
				return _003CUserCounting_003Ek__BackingField;
			}
		}

		public string RawConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRawConfig_003Ek__BackingField;
			}
		}

		public string UserProperties
		{
			[CompilerGenerated]
			get
			{
				return _003CUserProperties_003Ek__BackingField;
			}
		}

		public ExcludeEvents Exclude
		{
			[CompilerGenerated]
			get
			{
				return _003CExclude_003Ek__BackingField;
			}
		}

		public long? ReportMemorySize
		{
			[CompilerGenerated]
			get
			{
				return _003CReportMemorySize_003Ek__BackingField;
			}
		}

		public ResultConfig(long timeForRequest, int countForRequest, int eventParamsCount, long sessionTimeout, long devtodevIdTimeout, long serverTime, long aliveTimeout, long currencyAggregationTimeout, long numberOfCurrencies, long userCardKeysCount, ExcludeEvents exclude, bool userCounting, string rawConfig, string userProperties, long? reportMemorySize)
		{
		}
	}
}
