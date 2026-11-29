using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Sentry.Internal;
using Sentry.Protocol.Metrics;

namespace Sentry;

internal static class MetricHelper
{
	private static readonly RandomValuesFactory Random;

	private const int RollupInSeconds = 10;

	private const string InvalidMetricKeyOrNameCharactersPattern = "[^\\w\\-.]+";

	private const string InvalidTagKeyCharactersPattern = "[^\\w\\-.\\/]+";

	private const string InvalidMetricUnitCharactersPattern = "[^\\w]+";

	private static readonly DateTimeOffset UnixEpoch;

	private static readonly Regex InvalidMetricKeyOrNameCharacters;

	private static readonly Regex InvalidTagKeyCharacters;

	private static readonly Regex InvalidMetricUnitCharacters;

	internal static double FlushShift;

	private static readonly Lazy<KeyValuePair<string, string>[]> LazyTagValueReplacements;

	private static KeyValuePair<string, string>[] TagValueReplacements => null;

	internal static string SanitizeMetricKeyOrName(string input)
	{
		return null;
	}

	internal static string SanitizeTagKey(string input)
	{
		return null;
	}

	internal static string SanitizeMetricUnit(string input)
	{
		return null;
	}

	internal static long GetDayBucketKey(this DateTimeOffset timestamp)
	{
		return 0L;
	}

	internal static long GetTimeBucketKey(this DateTimeOffset timestamp)
	{
		return 0L;
	}

	internal static DateTimeOffset GetCutoff()
	{
		return default;
	}

	internal static string SanitizeTagValue(string input)
	{
		return null;
	}

	public static string GetMetricBucketKey(MetricType type, string metricKey, MeasurementUnit unit, IDictionary<string, string>? tags)
	{
		return null;
	}

	internal static string GetTagsKey(IDictionary<string, string>? tags)
	{
		return null;
	}
}
