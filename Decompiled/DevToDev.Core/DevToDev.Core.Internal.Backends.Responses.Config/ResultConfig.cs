namespace DevToDev.Core.Internal.Backends.Responses.Config;

internal sealed class ResultConfig : BaseConfig
{
	public long TimeForRequest { get; }

	public int CountForRequest { get; }

	public int EventParamsCount { get; }

	public long SessionTimeout { get; }

	public long DevToDevIdTimeout { get; }

	public long ServerTime { get; }

	public long AliveTimeout { get; }

	public long CurrencyAggregationTimeout { get; }

	public long NumberOfCurrencies { get; }

	public long UserCardKeysCount { get; }

	public bool UserCounting { get; }

	public string RawConfig { get; }

	public string UserProperties { get; }

	public ExcludeEvents Exclude { get; }

	public long? ReportMemorySize { get; }

	public ResultConfig(long timeForRequest, int countForRequest, int eventParamsCount, long sessionTimeout, long devtodevIdTimeout, long serverTime, long aliveTimeout, long currencyAggregationTimeout, long numberOfCurrencies, long userCardKeysCount, ExcludeEvents exclude, bool userCounting, string rawConfig, string userProperties, long? reportMemorySize)
	{
	}
}
