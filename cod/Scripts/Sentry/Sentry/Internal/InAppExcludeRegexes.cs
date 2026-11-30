using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class InAppExcludeRegexes
	{
		private const string LibMonoSgenPattern = "(^|[/\\\\])([^/\\\\]*libmonosgen[^/\\\\]*)$";

		private const string LibXamarinPattern = "(^|[/\\\\])([^/\\\\]*libxamarin[^/\\\\]*)$";

		[CompilerGenerated]
		private static readonly Regex _003CLibMonoSgen_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Regex _003CLibXamarin_003Ek__BackingField;

		internal static Regex LibMonoSgen
		{
			[CompilerGenerated]
			get
			{
				return _003CLibMonoSgen_003Ek__BackingField;
			}
		}

		internal static Regex LibXamarin
		{
			[CompilerGenerated]
			get
			{
				return _003CLibXamarin_003Ek__BackingField;
			}
		}
	}
}
