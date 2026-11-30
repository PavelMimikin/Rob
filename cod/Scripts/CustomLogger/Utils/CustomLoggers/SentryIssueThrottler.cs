using System;
using System.Collections.Generic;

namespace Utils.CustomLoggers
{
	public class SentryIssueThrottler
	{
		private const int _stackTracePrefixLength = 200;

		private const int _maxTrackedIssues = 100;

		private static readonly Lazy<SentryIssueThrottler> _instance;

		private readonly Dictionary<int, DateTime> _lastSendTimes;

		public static SentryIssueThrottler Instance
		{
			get
			{
				return null;
			}
		}

		public TimeSpan DedupeWindow { get; set; }

		private SentryIssueThrottler()
		{
		}

		public bool ShouldSend(string message)
		{
			return false;
		}

		public bool ShouldSend(Exception exception)
		{
			return false;
		}

		private bool ShouldSend(int hash)
		{
			return false;
		}

		private static int GetStackTraceHash(string stackTrace)
		{
			return 0;
		}
	}
}
