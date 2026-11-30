using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Diagnostics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ExceptionExtensions
	{
		[Nullable(2)]
		private static readonly FieldInfo stackTraceString;

		private static void SetStackTracesString(this Exception exception, string value)
		{
		}

		public static T Demystify<T>(this T exception) where T : Exception
		{
			return null;
		}

		public static string ToStringDemystified(this Exception exception)
		{
			return null;
		}
	}
}
