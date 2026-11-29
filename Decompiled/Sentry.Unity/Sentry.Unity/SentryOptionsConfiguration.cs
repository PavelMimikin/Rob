using UnityEngine;

namespace Sentry.Unity;

public abstract class SentryOptionsConfiguration : ScriptableObject
{
	public static readonly string Template;

	public static string GetAssetPath(string scriptName)
	{
		return null;
	}

	public abstract void Configure(SentryUnityOptions options);
}
