using System;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity;

[Serializable]
public sealed class SentryCliOptions : ScriptableObject
{
	internal const string ConfigName = "SentryCliOptions";

	public const string EditorMenuPath = "Tools -> Sentry -> Debug Symbols";

	[field: SerializeField]
	public bool UploadSymbols { get; set; }

	[field: SerializeField]
	public bool UploadDevelopmentSymbols { get; set; }

	[field: SerializeField]
	public bool UploadSources { get; set; }

	[field: SerializeField]
	public string? UrlOverride { get; set; }

	[field: SerializeField]
	public string? Auth { get; set; }

	[field: SerializeField]
	public string? Organization { get; set; }

	[field: SerializeField]
	public string? Project { get; set; }

	[field: SerializeField]
	public bool IgnoreCliErrors { get; set; }

	[field: SerializeField]
	public SentryCliOptionsConfiguration? CliOptionsConfiguration { get; set; }

	internal static string GetConfigPath(string? notDefaultConfigName = null)
	{
		return null;
	}

	private static void MissingFieldWarning(IDiagnosticLogger? logger, string name)
	{
	}

	public bool IsValid(IDiagnosticLogger? logger, bool isDevelopmentBuild)
	{
		return false;
	}
}
