using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class EnumUtils
	{
		private const char EnumSeparatorChar = ',';

		private const string EnumSeparatorString = ", ";

		[Nullable(new byte[] { 1, 0, 1, 2, 1 })]
		private static readonly ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo> ValuesAndNamesPerEnum;

		private static CamelCaseNamingStrategy _camelCaseNamingStrategy;

		private static EnumInfo InitializeValuesAndNames([Nullable(new byte[] { 0, 1, 2 })] StructMultiKey<Type, NamingStrategy> key)
		{
			return null;
		}

		[NullableContext(0)]
		public static IList<T> GetFlagsValues<T>(T value) where T : struct
		{
			return null;
		}

		public static bool TryToString(Type enumType, object value, bool camelCase, [Nullable(2)][NotNullWhen(true)] out string name)
		{
			name = null;
			return false;
		}

		public static bool TryToString(Type enumType, object value, [Nullable(2)] NamingStrategy namingStrategy, [Nullable(2)][NotNullWhen(true)] out string name)
		{
			name = null;
			return false;
		}

		private static string InternalFlagsFormat(EnumInfo entry, ulong result)
		{
			return null;
		}

		public static EnumInfo GetEnumValuesAndNames(Type enumType)
		{
			return null;
		}

		private static ulong ToUInt64(object value)
		{
			return 0uL;
		}

		public static object ParseEnum(Type enumType, [Nullable(2)] NamingStrategy namingStrategy, string value, bool disallowNumber)
		{
			return null;
		}

		private static int? MatchName(string value, string[] enumNames, string[] resolvedNames, int valueIndex, int valueSubstringLength, StringComparison comparison)
		{
			return null;
		}

		private static int? FindIndexByName(string[] enumNames, string value, int valueIndex, int valueSubstringLength, StringComparison comparison)
		{
			return null;
		}
	}
}
