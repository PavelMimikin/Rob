using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;

namespace Newtonsoft.Json
{
	[NullableContext(1)]
	[Nullable(0)]
	public static class JsonConvert
	{
		public static readonly string True;

		public static readonly string False;

		public static readonly string Null;

		public static readonly string Undefined;

		public static readonly string PositiveInfinity;

		public static readonly string NegativeInfinity;

		public static readonly string NaN;

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		public static Func<JsonSerializerSettings> DefaultSettings
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public static string ToString(DateTime value)
		{
			return null;
		}

		public static string ToString(DateTime value, DateFormatHandling format, DateTimeZoneHandling timeZoneHandling)
		{
			return null;
		}

		public static string ToString(DateTimeOffset value)
		{
			return null;
		}

		public static string ToString(DateTimeOffset value, DateFormatHandling format)
		{
			return null;
		}

		public static string ToString(bool value)
		{
			return null;
		}

		public static string ToString(char value)
		{
			return null;
		}

		public static string ToString(Enum value)
		{
			return null;
		}

		public static string ToString(int value)
		{
			return null;
		}

		public static string ToString(short value)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static string ToString(ushort value)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static string ToString(uint value)
		{
			return null;
		}

		public static string ToString(long value)
		{
			return null;
		}

		private static string ToStringInternal(BigInteger value)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static string ToString(ulong value)
		{
			return null;
		}

		public static string ToString(float value)
		{
			return null;
		}

		internal static string ToString(float value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return null;
		}

		private static string EnsureFloatFormat(double value, string text, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return null;
		}

		public static string ToString(double value)
		{
			return null;
		}

		internal static string ToString(double value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			return null;
		}

		private static string EnsureDecimalPlace(double value, string text)
		{
			return null;
		}

		private static string EnsureDecimalPlace(string text)
		{
			return null;
		}

		public static string ToString(byte value)
		{
			return null;
		}

		[CLSCompliant(false)]
		public static string ToString(sbyte value)
		{
			return null;
		}

		public static string ToString(decimal value)
		{
			return null;
		}

		public static string ToString(Guid value)
		{
			return null;
		}

		internal static string ToString(Guid value, char quoteChar)
		{
			return null;
		}

		public static string ToString(TimeSpan value)
		{
			return null;
		}

		internal static string ToString(TimeSpan value, char quoteChar)
		{
			return null;
		}

		public static string ToString([Nullable(2)] Uri value)
		{
			return null;
		}

		internal static string ToString(Uri value, char quoteChar)
		{
			return null;
		}

		public static string ToString([Nullable(2)] string value)
		{
			return null;
		}

		public static string ToString([Nullable(2)] string value, char delimiter)
		{
			return null;
		}

		public static string ToString([Nullable(2)] string value, char delimiter, StringEscapeHandling stringEscapeHandling)
		{
			return null;
		}

		public static string ToString([Nullable(2)] object value)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static string SerializeObject([Nullable(2)] object value)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static string SerializeObject([Nullable(2)] object value, Formatting formatting)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static string SerializeObject([Nullable(2)] object value, params JsonConverter[] converters)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static string SerializeObject([Nullable(2)] object value, Formatting formatting, params JsonConverter[] converters)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static string SerializeObject(object value, JsonSerializerSettings settings)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static string SerializeObject(object value, Type type, JsonSerializerSettings settings)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static string SerializeObject(object value, Formatting formatting, JsonSerializerSettings settings)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static string SerializeObject(object value, Type type, Formatting formatting, JsonSerializerSettings settings)
		{
			return null;
		}

		private static string SerializeObjectInternal([Nullable(2)] object value, [Nullable(2)] Type type, JsonSerializer jsonSerializer)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static object DeserializeObject(string value)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static object DeserializeObject(string value, JsonSerializerSettings settings)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static object DeserializeObject(string value, Type type)
		{
			return null;
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static T DeserializeObject<T>([Nullable(1)] string value)
		{
			return default(T);
		}

		[DebuggerStepThrough]
		public static T DeserializeAnonymousType<T>(string value, T anonymousTypeObject)
		{
			return default(T);
		}

		[DebuggerStepThrough]
		public static T DeserializeAnonymousType<T>(string value, T anonymousTypeObject, JsonSerializerSettings settings)
		{
			return default(T);
		}

		[DebuggerStepThrough]
		public static T DeserializeObject<T>(string value, params JsonConverter[] converters)
		{
			return default(T);
		}

		[NullableContext(2)]
		[DebuggerStepThrough]
		public static T DeserializeObject<T>([Nullable(1)] string value, JsonSerializerSettings settings)
		{
			return default(T);
		}

		[DebuggerStepThrough]
		public static object DeserializeObject(string value, Type type, params JsonConverter[] converters)
		{
			return null;
		}

		[NullableContext(2)]
		public static object DeserializeObject([Nullable(1)] string value, Type type, JsonSerializerSettings settings)
		{
			return null;
		}

		[DebuggerStepThrough]
		public static void PopulateObject(string value, object target)
		{
		}

		public static void PopulateObject(string value, object target, [Nullable(2)] JsonSerializerSettings settings)
		{
		}

		public static string SerializeXmlNode([Nullable(2)] XmlNode node)
		{
			return null;
		}

		public static string SerializeXmlNode([Nullable(2)] XmlNode node, Formatting formatting)
		{
			return null;
		}

		public static string SerializeXmlNode([Nullable(2)] XmlNode node, Formatting formatting, bool omitRootObject)
		{
			return null;
		}

		public static XmlDocument DeserializeXmlNode(string value)
		{
			return null;
		}

		[NullableContext(2)]
		public static XmlDocument DeserializeXmlNode([Nullable(1)] string value, string deserializeRootElementName)
		{
			return null;
		}

		[NullableContext(2)]
		public static XmlDocument DeserializeXmlNode([Nullable(1)] string value, string deserializeRootElementName, bool writeArrayAttribute)
		{
			return null;
		}

		[NullableContext(2)]
		public static XmlDocument DeserializeXmlNode([Nullable(1)] string value, string deserializeRootElementName, bool writeArrayAttribute, bool encodeSpecialCharacters)
		{
			return null;
		}

		public static string SerializeXNode([Nullable(2)] XObject node)
		{
			return null;
		}

		public static string SerializeXNode([Nullable(2)] XObject node, Formatting formatting)
		{
			return null;
		}

		public static string SerializeXNode([Nullable(2)] XObject node, Formatting formatting, bool omitRootObject)
		{
			return null;
		}

		public static XDocument DeserializeXNode(string value)
		{
			return null;
		}

		[NullableContext(2)]
		public static XDocument DeserializeXNode([Nullable(1)] string value, string deserializeRootElementName)
		{
			return null;
		}

		[NullableContext(2)]
		public static XDocument DeserializeXNode([Nullable(1)] string value, string deserializeRootElementName, bool writeArrayAttribute)
		{
			return null;
		}

		[NullableContext(2)]
		public static XDocument DeserializeXNode([Nullable(1)] string value, string deserializeRootElementName, bool writeArrayAttribute, bool encodeSpecialCharacters)
		{
			return null;
		}
	}
}
