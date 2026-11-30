using System;

namespace DevToDev.Utils.Logger
{
	internal static class DTDUnityLogger
	{
		private static Action<int, string> onDebugHandler;

		private static ELogLevel eLogLevel;

		public static string SDKVersion { get; set; }

		public static ELogLevel ELogLevel
		{
			get
			{
				return ELogLevel.Unknown;
			}
			set
			{
			}
		}

		internal static Action<int, string> OnDebugHandler
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private static bool NeedToLog(ELogLevel eLog)
		{
			return false;
		}

		public static void Warning(string message)
		{
		}

		public static void Error(string message)
		{
		}

		public static void Debug(string message)
		{
		}

		public static void Trace(string message)
		{
		}

		private static string FormatMessage(string message)
		{
			return null;
		}

		public static void Log(ELogLevel eLogLevel, string message)
		{
		}

		private static void DefaultUnityLogger(int logLevel, string message)
		{
		}
	}
}
