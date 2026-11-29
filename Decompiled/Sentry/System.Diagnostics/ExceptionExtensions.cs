using System.Reflection;

namespace System.Diagnostics;

internal static class ExceptionExtensions
{
	private static readonly FieldInfo? stackTraceString;

	private static void SetStackTracesString(this Exception exception, string value)
	{
	}

	public static T Demystify<T>(this T exception) where T : notnull, Exception
	{
		return null;
	}

	public static string ToStringDemystified(this Exception exception)
	{
		return null;
	}
}
