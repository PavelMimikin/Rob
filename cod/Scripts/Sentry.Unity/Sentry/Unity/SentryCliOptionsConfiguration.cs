using System.Runtime.CompilerServices;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class SentryCliOptionsConfiguration : ScriptableObject
	{
		public static readonly string Template;

		public static string GetAssetPath(string scriptName)
		{
			return null;
		}

		public abstract void Configure(SentryCliOptions cliOptions);
	}
}
