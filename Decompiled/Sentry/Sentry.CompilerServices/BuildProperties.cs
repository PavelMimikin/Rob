using System.Collections.Generic;

namespace Sentry.CompilerServices;

public static class BuildProperties
{
	internal static IReadOnlyDictionary<string, string>? Values { get; set; }

	public static void Initialize(Dictionary<string, string> properties)
	{
	}
}
