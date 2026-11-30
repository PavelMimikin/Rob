using System;
using System.Diagnostics;
using UnityEngine;

namespace AK.Wwise.Unity.Logging
{
	public static class WwiseLogger
	{
		private const string WwiseUnityMessagePrefix = "WwiseUnity: ";

		private const string DeprecationNotice = "This functionality is deprecated and will be removed in a future major release.";

		private static LogLevel s_logLevel;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		public static void RefreshLogLevel()
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void Error(string message)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void Warning(string message)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void Log(string message)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void Verbose(string message)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void VeryVerbose(string message)
		{
		}

		[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Error, format, args) instead.")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void ErrorFormat(string format, params object[] args)
		{
		}

		[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Warning, format, args) instead.")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void WarningFormat(string format, params object[] args)
		{
		}

		[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Log, format, args) instead.")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat(string format, params object[] args)
		{
		}

		[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Log, LogLevel.Verbose, format, args) instead.")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void VerboseFormat(string format, params object[] args)
		{
		}

		[Obsolete("This functionality is deprecated and will be removed in a future major release. Use LogFormat(LogLevel.Log, LogLevel.VeryVerbose, format, args) instead.")]
		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void VeryVerboseFormat(string format, params object[] args)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void Log(LogLevel logLevel, string message)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat(LogLevel logLevel, string format, params object[] args)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1>(LogLevel logLevel, string format, T1 arg1)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2>(LogLevel logLevel, string format, T1 arg1, T2 arg2)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5, T6>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5, T6, T7>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5, T6, T7, T8>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11)
		{
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		[Conditional("WWISE_ENABLE_LOGS_IN_RELEASE")]
		public static void LogFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(LogLevel logLevel, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12)
		{
		}

		private static void LogToUnity(LogLevel logLevel, string format, params object[] args)
		{
		}
	}
}
