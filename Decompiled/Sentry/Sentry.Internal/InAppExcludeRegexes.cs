using System.Text.RegularExpressions;

namespace Sentry.Internal;

internal static class InAppExcludeRegexes
{
	private const string LibMonoSgenPattern = "(^|[/\\\\])([^/\\\\]*libmonosgen[^/\\\\]*)$";

	private const string LibXamarinPattern = "(^|[/\\\\])([^/\\\\]*libxamarin[^/\\\\]*)$";

	internal static Regex LibMonoSgen { get; }

	internal static Regex LibXamarin { get; }
}
