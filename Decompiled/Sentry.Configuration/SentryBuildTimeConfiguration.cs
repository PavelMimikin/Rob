using Sentry.Unity;
using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Resources/Sentry/SentryBuildTimeConfiguration.asset", menuName = "Sentry/SentryBuildTimeConfiguration", order = 999)]
public class SentryBuildTimeConfiguration : SentryCliOptionsConfiguration
{
	public override void Configure(SentryCliOptions cliOptions)
	{
	}
}
