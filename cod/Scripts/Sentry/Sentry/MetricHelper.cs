using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Sentry.Internal;
using Sentry.Protocol.Metrics;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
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

		[Nullable(new byte[] { 1, 1, 0, 1, 1 })]
		private static readonly Lazy<KeyValuePair<string, string>[]> LazyTagValueReplacements;

		[Nullable(new byte[] { 1, 0, 1, 1 })]
		private static KeyValuePair<string, string>[] TagValueReplacements
		{
			get
			{
				return null;
			}
		}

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
			return default(DateTimeOffset);
		}

		internal static string SanitizeTagValue(string input)
		{
			return null;
		}

		public static string GetMetricBucketKey(MetricType type, string metricKey, MeasurementUnit unit, [Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags)
		{
			return null;
		}

		internal static string GetTagsKey([Nullable(new byte[] { 2, 1, 1 })] IDictionary<string, string> tags)
		{
			return null;
		}
	}
}
