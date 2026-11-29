using System.Collections.Generic;
using System.Text;

namespace System.Diagnostics;

internal static class TypeNameHelper
{
	private struct DisplayNameOptions(bool fullName, bool includeGenericParameterNames)
	{
		public bool FullName { get; } = false;

		public bool IncludeGenericParameterNames { get; } = false;
	}

	public static readonly Dictionary<Type, string> BuiltInTypeNames;

	public static readonly Dictionary<string, string> FSharpTypeNames;

	public static string GetTypeDisplayName(Type type, bool fullName = true, bool includeGenericParameterNames = false)
	{
		return null;
	}

	public static StringBuilder AppendTypeDisplayName(this StringBuilder builder, Type type, bool fullName = true, bool includeGenericParameterNames = false)
	{
		return null;
	}

	public static string GetTypeNameForGenericType(Type type)
	{
		return null;
	}

	private static void ProcessType(StringBuilder builder, Type type, DisplayNameOptions options)
	{
	}

	private static void ProcessArrayType(StringBuilder builder, Type type, DisplayNameOptions options)
	{
	}

	private static void ProcessGenericType(StringBuilder builder, Type type, Type[] genericArguments, int length, DisplayNameOptions options)
	{
	}
}
