using System;
using System.Diagnostics;
using DevToDev.Core.External.Modules.Logging;
using DevToDev.Core.External.Tools.Queue;

namespace DevToDev.Core.Internal.Logs
{
	internal static class Log
	{
		private const string LOG_FILE_NAME = "devtodev.log";

		private static ELogLevel currentLogLevel;

		public static ELogLevel StackTraceLevel;

		public static bool LogToFileEnabled;

		public static ILogStreamer LogStreamer;

		public static LogMessageHandler LogMessageEventHandler;

		private static readonly ITaskQueue FileWriteQueue;

		public static bool ManualTestLogs;

		public static ELogLevel LogLevel
		{
			get
			{
				return ELogLevel.Unknown;
			}
			set
			{
			}
		}

		static Log()
		{
		}

		[Conditional("DEVELOP")]
		public static void Develop(string key, object sender, string message)
		{
		}

		[Conditional("DEVELOP")]
		public static void Develop(string key, object sender, Exception exception)
		{
		}

		[Conditional("DEBUG")]
		public static void MTest(string message, bool requireStackTrace = false)
		{
		}

		public static void Debug(object sender, string message)
		{
		}

		public static void Debug(object sender, Exception exception)
		{
		}

		public static void Info(object sender, string message)
		{
		}

		public static void Info(object sender, Exception exception)
		{
		}

		public static void Warning(object sender, string message)
		{
		}

		public static void Warning(object sender, Exception exception)
		{
		}

		public static void Error(object sender, string message)
		{
		}

		public static void Error(object sender, Exception exception)
		{
		}

		private static void WriteLine(ELogLevel logLevel, object sender, string message)
		{
		}

		private static void WriteToFile(string message)
		{
		}

		private static string GetLogFilePath()
		{
			return null;
		}

		private static string GetStackTrace(bool withoutInternalCode = true)
		{
			return null;
		}
	}
}
