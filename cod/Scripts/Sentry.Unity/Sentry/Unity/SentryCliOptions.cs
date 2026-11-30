using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity
{
	[Serializable]
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class SentryCliOptions : ScriptableObject
	{
		[Nullable(1)]
		internal const string ConfigName = "SentryCliOptions";

		[Nullable(1)]
		public const string EditorMenuPath = "Tools -> Sentry -> Debug Symbols";

		[field: SerializeField]
		public bool UploadSymbols { get; set; }

		[field: SerializeField]
		public bool UploadDevelopmentSymbols { get; set; }

		[field: SerializeField]
		public bool UploadSources { get; set; }

		[field: SerializeField]
		public string UrlOverride { get; set; }

		[field: SerializeField]
		public string Auth { get; set; }

		[field: SerializeField]
		public string Organization { get; set; }

		[field: SerializeField]
		public string Project { get; set; }

		[field: SerializeField]
		public bool IgnoreCliErrors { get; set; }

		[field: SerializeField]
		public SentryCliOptionsConfiguration CliOptionsConfiguration { get; set; }

		[NullableContext(1)]
		internal static string GetConfigPath([Nullable(2)] string notDefaultConfigName = null)
		{
			return null;
		}

		[NullableContext(1)]
		private static void MissingFieldWarning([Nullable(2)] IDiagnosticLogger logger, string name)
		{
		}

		public bool IsValid(IDiagnosticLogger logger, bool isDevelopmentBuild)
		{
			return false;
		}
	}
}
