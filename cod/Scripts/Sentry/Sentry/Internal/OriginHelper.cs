using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class OriginHelper
	{
		internal const string Manual = "manual";

		private const string ValidOriginPattern = "^(auto|manual)(\\.[\\w]+){0,3}$";

		private static readonly Regex ValidOrigin;

		[NullableContext(2)]
		public static bool IsValidOrigin(string value)
		{
			return false;
		}

		internal static string TryParse(string origin)
		{
			return null;
		}

		public static void SetOrigin(this ISpan span, string origin)
		{
		}
	}
}
