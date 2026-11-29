using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal;

internal static class ObjectExtensions
{
	private static ConditionalWeakTable<object, Dictionary<string, object?>> Map { get; }

	private static Dictionary<string, object> AssociatedProperties(this object source)
	{
		return null;
	}

	public static void SetFused(this object source, string propertyName, object? value)
	{
	}

	public static void SetFused<T>(this object source, T value) where T : notnull
	{
	}

	public static T? GetFused<T>(this object source, string? propertyName = null)
	{
		return default;
	}
}
