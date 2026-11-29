using System.Collections.Generic;
using Framework.Value.Values;

namespace Framework.Value.Extensions;

public static class ValueExtension
{
	public static bool AsBool(this IValue self, bool defaultValue)
	{
		return false;
	}

	public static byte AsByte(this IValue self, byte defaultValue)
	{
		return 0;
	}

	public static short AsShort(this IValue self, short defaultValue)
	{
		return 0;
	}

	public static int AsInt(this IValue self, int defaultValue)
	{
		return 0;
	}

	public static long AsLong(this IValue self, long defaultValue)
	{
		return 0L;
	}

	public static float AsFloat(this IValue self, float defaultValue)
	{
		return 0f;
	}

	public static double AsDouble(this IValue self, double defaultValue)
	{
		return 0.0;
	}

	public static string? AsString(this IValue self, string? defaultValue)
	{
		return null;
	}

	public static byte[] AsByteArray(this IValue self, byte[] defaultValue)
	{
		return null;
	}

	public static IReadOnlyList<IValue> AsList(this IValue self, IReadOnlyList<IValue> defaultValue)
	{
		return null;
	}
}
