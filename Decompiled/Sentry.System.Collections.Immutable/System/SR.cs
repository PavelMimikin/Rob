using System.Resources;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => null;

	internal static string Arg_KeyNotFoundWithKey => null;

	internal static string ArrayInitializedStateNotEqual => null;

	internal static string ArrayLengthsNotEqual => null;

	internal static string CannotFindOldValue => null;

	internal static string CapacityMustBeGreaterThanOrEqualToCount => null;

	internal static string CapacityMustEqualCountOnMove => null;

	internal static string CollectionModifiedDuringEnumeration => null;

	internal static string DuplicateKey => null;

	internal static string InvalidEmptyOperation => null;

	internal static string InvalidOperationOnDefaultArray => null;

	private static bool UsingResourceKeys()
	{
		return false;
	}

	internal static string GetResourceString(string resourceKey, string? defaultString = null)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object? p1)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object? p1, object? p2)
	{
		return null;
	}

	internal static string? Format(string resourceFormat, object? p1, object? p2, object? p3)
	{
		return null;
	}

	internal static string Format(string resourceFormat, params object?[]? args)
	{
		return null;
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, object? p1)
	{
		return null;
	}

	internal static string? Format(IFormatProvider? provider, string resourceFormat, object? p1, object? p2)
	{
		return null;
	}

	internal static string? Format(IFormatProvider? provider, string resourceFormat, object? p1, object? p2, object? p3)
	{
		return null;
	}

	internal static string Format(IFormatProvider? provider, string resourceFormat, params object?[]? args)
	{
		return null;
	}
}
