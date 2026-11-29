using Sentry.Unity;
using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Resources/Sentry/SentryRuntimeConfiguration.asset", menuName = "Sentry/SentryRuntimeConfiguration", order = 999)]
public class SentryRuntimeConfiguration : SentryOptionsConfiguration
{
	public override void Configure(SentryUnityOptions options)
	{
	}

	private static string CleanLoggingMessage(string message)
	{
		return null;
	}
}
