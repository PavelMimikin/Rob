using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ConvertUtils
	{
		[NullableContext(0)]
		internal enum ConvertResult
		{
			Success = 0,
			CannotConvertNull = 1,
			NotInstantiableType = 2,
			NoValidConversion = 3
		}

		private static readonly Dictionary<Type, PrimitiveTypeCode> TypeCodeMap;

		private static readonly TypeInformation[] PrimitiveTypeCodes;

		[Nullable(new byte[] { 1, 0, 1, 1, 2, 2, 2 })]
		private static readonly ThreadSafeStore<StructMultiKey<Type, Type>, Func<object, object>> CastConverters;

		public static PrimitiveTypeCode GetTypeCode(Type t)
		{
			return PrimitiveTypeCode.Empty;
		}

		public static PrimitiveTypeCode GetTypeCode(Type t, out bool isEnum)
		{
			isEnum = default(bool);
			return PrimitiveTypeCode.Empty;
		}

		public static TypeInformation GetTypeInformation(IConvertible convertable)
		{
			return null;
		}

		public static bool IsConvertible(Type t)
		{
			return false;
		}

		public static TimeSpan ParseTimeSpan(string input)
		{
			return default(TimeSpan);
		}

		[NullableContext(2)]
		private static Func<object, object> CreateCastConverter([Nullable(new byte[] { 0, 1, 1 })] StructMultiKey<Type, Type> t)
		{
			return null;
		}

		internal static BigInteger ToBigInteger(object value)
		{
			return default(BigInteger);
		}

		public static object FromBigInteger(BigInteger i, Type targetType)
		{
			return null;
		}

		public static object Convert(object initialValue, CultureInfo culture, Type targetType)
		{
			return null;
		}

		private static bool TryConvert([Nullable(2)] object initialValue, CultureInfo culture, Type targetType, [Nullable(2)] out object value)
		{
			value = null;
			return false;
		}

		private static ConvertResult TryConvertInternal([Nullable(2)] object initialValue, CultureInfo culture, Type targetType, [Nullable(2)] out object value)
		{
			value = null;
			return ConvertResult.Success;
		}

		public static object ConvertOrCast([Nullable(2)] object initialValue, CultureInfo culture, Type targetType)
		{
			return null;
		}

		private static object EnsureTypeAssignable([Nullable(2)] object value, Type initialType, Type targetType)
		{
			return null;
		}

		public static bool VersionTryParse(string input, [Nullable(2)][NotNullWhen(true)] out Version result)
		{
			result = null;
			return false;
		}

		public static bool IsInteger(object value)
		{
			return false;
		}

		public static ParseResult Int32TryParse(char[] chars, int start, int length, out int value)
		{
			value = default(int);
			return ParseResult.None;
		}

		public static ParseResult Int64TryParse(char[] chars, int start, int length, out long value)
		{
			value = default(long);
			return ParseResult.None;
		}

		public static ParseResult DecimalTryParse(char[] chars, int start, int length, out decimal value)
		{
			value = default(decimal);
			return ParseResult.None;
		}

		public static bool TryConvertGuid(string s, out Guid g)
		{
			g = default(Guid);
			return false;
		}

		public static bool TryHexTextToInt(char[] text, int start, int end, out int value)
		{
			value = default(int);
			return false;
		}
	}
}
