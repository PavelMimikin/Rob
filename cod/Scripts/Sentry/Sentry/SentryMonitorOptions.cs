using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public class SentryMonitorOptions : ISentryJsonSerializable
	{
		[Nullable(1)]
		private const string ValidCrontabPattern = "^(\\*(\\/([1-9][0-9]*))?|([0-5]?\\d)|([0-5]?\\d)-([0-5]?\\d)(\\/([1-9][0-9]*))?)(,(\\*(\\/([1-9][0-9]*))?|([0-5]?\\d)|([0-5]?\\d)-([0-5]?\\d)(\\/([1-9][0-9]*))?))*(\\s+)(\\*(\\/([1-9][0-9]*))?|([01]?\\d|2[0-3])|([01]?\\d|2[0-3])-([01]?\\d|2[0-3])(\\/([1-9][0-9]*))?)(,(\\*(\\/([1-9][0-9]*))?|([01]?\\d|2[0-3])|([01]?\\d|2[0-3])-([01]?\\d|2[0-3])(\\/([1-9][0-9]*))?))*(\\s+)(\\*(\\/([1-9][0-9]*))?|([1-9]|[12]\\d|3[01])|([1-9]|[12]\\d|3[01])-([1-9]|[12]\\d|3[01])(\\/([1-9][0-9]*))?)(,(\\*(\\/([1-9][0-9]*))?|([1-9]|[12]\\d|3[01])|([1-9]|[12]\\d|3[01])-([1-9]|[12]\\d|3[01])(\\/([1-9][0-9]*))?))*(\\s+)(\\*(\\/([1-9][0-9]*))?|([1-9]|1[0-2])|([1-9]|1[0-2])-([1-9]|1[0-2])(\\/([1-9][0-9]*))?)(,(\\*(\\/([1-9][0-9]*))?|([1-9]|1[0-2])|([1-9]|1[0-2])-([1-9]|1[0-2])(\\/([1-9][0-9]*))?))*(\\s+)(\\*(\\/([1-9][0-9]*))?|[0-7]|(MON|TUE|WED|THU|FRI|SAT|SUN)|[0-7]-[0-7](\\/([1-9][0-9]*))?|(MON|TUE|WED|THU|FRI|SAT|SUN)-(MON|TUE|WED|THU|FRI|SAT|SUN)(\\/([1-9][0-9]*))?)(,(\\*(\\/([1-9][0-9]*))?|[0-7]|(MON|TUE|WED|THU|FRI|SAT|SUN)|[0-7]-[0-7](\\/([1-9][0-9]*))?|(MON|TUE|WED|THU|FRI|SAT|SUN)-(MON|TUE|WED|THU|FRI|SAT|SUN)(\\/([1-9][0-9]*))?))*$";

		private SentryMonitorScheduleType _type;

		private string _crontab;

		private int? _interval;

		private SentryMonitorInterval? _unit;

		[Nullable(1)]
		private static readonly Regex ValidCrontab;

		private int? _failureIssueThreshold;

		private int? _recoveryThreshold;

		public TimeSpan? CheckInMargin { get; set; }

		public TimeSpan? MaxRuntime { get; set; }

		public int? FailureIssueThreshold
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int? RecoveryThreshold
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string TimeZone { get; set; }

		public string Owner { get; set; }

		[NullableContext(1)]
		public void Interval(string crontab)
		{
		}

		public void Interval(int interval, SentryMonitorInterval unit)
		{
		}

		internal SentryMonitorOptions()
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		private static string TypeToString(SentryMonitorScheduleType type)
		{
			return null;
		}
	}
}
