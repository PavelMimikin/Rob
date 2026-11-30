using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Loggings
{
	public static class UMLogger
	{
		private static Queue<UMLogInfo> logQueue;

		private static readonly object lockedObject;

		private static readonly List<ILogAppender> appenderList;

		private static int threadID;

		public static IList<ILogAppender> Appenders
		{
			get
			{
				return null;
			}
		}

		internal static bool IsFlushing { get; private set; }

		public static event EventHandler<AppendExceptionEventArgs> AppendExceptionOccured
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static void Trace(object message, params string[] tags)
		{
		}

		public static void Debug(object message, params string[] tags)
		{
		}

		public static void Information(object message, params string[] tags)
		{
		}

		public static void Warning(object message, params string[] tags)
		{
		}

		public static void Error(object message, params string[] tags)
		{
		}

		public static void ErrorException(Exception exception, params string[] tags)
		{
		}

		public static void Critical(object message, params string[] tags)
		{
		}

		public static void CriticalException(Exception exception, params string[] tags)
		{
		}

		public static void None(object message, params string[] tags)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal static void Initialize()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal static void Flush()
		{
		}

		private static bool TryDequeueLogInfo(out UMLogInfo logInfo)
		{
			logInfo = default(UMLogInfo);
			return false;
		}

		private static void EnqueueLogInfo(UMLogLevel logLevel, object message, params string[] tags)
		{
		}

		private static void EnqueueExceptionInfo(UMLogLevel logLevel, Exception exception, params string[] tags)
		{
		}
	}
}
