using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils.CustomLoggers
{
	public static class CustomLogger
	{
		public const string ContextOpen = "[";

		public const string ContextClose = "]";

		[CompilerGenerated]
		private static readonly ILogger _003CDefault_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ILogger _003CCheat_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ILogger _003CNetwork_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ILogger _003CLoading_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ILogger _003CEOS_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ILogger _003CTutorial_003Ek__BackingField;

		[field: ThreadStatic]
		public static bool IsLogging { get; set; }

		[field: ThreadStatic]
		public static string LoggingPrefix { get; set; }

		[field: ThreadStatic]
		public static string LoggingSuffix { get; set; }

		public static ILogger Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		public static ILogger Cheat
		{
			[CompilerGenerated]
			get
			{
				return _003CCheat_003Ek__BackingField;
			}
		}

		public static ILogger Network
		{
			[CompilerGenerated]
			get
			{
				return _003CNetwork_003Ek__BackingField;
			}
		}

		public static ILogger Loading
		{
			[CompilerGenerated]
			get
			{
				return _003CLoading_003Ek__BackingField;
			}
		}

		public static ILogger EOS
		{
			[CompilerGenerated]
			get
			{
				return _003CEOS_003Ek__BackingField;
			}
		}

		public static ILogger Tutorial
		{
			[CompilerGenerated]
			get
			{
				return _003CTutorial_003Ek__BackingField;
			}
		}

		static CustomLogger()
		{
		}

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Init()
		{
		}
	}
}
