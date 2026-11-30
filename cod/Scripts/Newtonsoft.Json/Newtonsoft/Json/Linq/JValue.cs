using System;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq.Expressions;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	[NullableContext(2)]
	[Nullable(0)]
	public class JValue : JToken, IEquatable<JValue>, IFormattable, IComparable, IComparable<JValue>, IConvertible
	{
		[NullableContext(1)]
		[Nullable(new byte[] { 0, 1 })]
		private class JValueDynamicProxy : DynamicProxy<JValue>
		{
			public override bool TryConvert(JValue instance, ConvertBinder binder, [Nullable(2)][NotNullWhen(true)] out object result)
			{
				result = null;
				return false;
			}

			public override bool TryBinaryOperation(JValue instance, BinaryOperationBinder binder, object arg, [Nullable(2)][NotNullWhen(true)] out object result)
			{
				result = null;
				return false;
			}
		}

		private JTokenType _valueType;

		private object _value;

		public override bool HasValues
		{
			get
			{
				return false;
			}
		}

		public override JTokenType Type
		{
			get
			{
				return JTokenType.None;
			}
		}

		public new object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[NullableContext(1)]
		public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, params JsonConverter[] converters)
		{
			return null;
		}

		internal JValue(object value, JTokenType type)
		{
		}

		[NullableContext(1)]
		internal JValue(JValue other, [Nullable(2)] JsonCloneSettings settings)
		{
		}

		[NullableContext(1)]
		public JValue(JValue other)
		{
		}

		public JValue(long value)
		{
		}

		public JValue(decimal value)
		{
		}

		public JValue(char value)
		{
		}

		[CLSCompliant(false)]
		public JValue(ulong value)
		{
		}

		public JValue(double value)
		{
		}

		public JValue(float value)
		{
		}

		public JValue(DateTime value)
		{
		}

		public JValue(DateTimeOffset value)
		{
		}

		public JValue(bool value)
		{
		}

		public JValue(string value)
		{
		}

		public JValue(Guid value)
		{
		}

		public JValue(Uri value)
		{
		}

		public JValue(TimeSpan value)
		{
		}

		public JValue(object value)
		{
		}

		[NullableContext(1)]
		internal override bool DeepEquals(JToken node)
		{
			return false;
		}

		[NullableContext(1)]
		private static int CompareBigInteger(BigInteger i1, object i2)
		{
			return 0;
		}

		internal static int Compare(JTokenType valueType, object objA, object objB)
		{
			return 0;
		}

		[NullableContext(1)]
		private static int CompareFloat(object objA, object objB)
		{
			return 0;
		}

		private static bool Operation(ExpressionType operation, object objA, object objB, out object result)
		{
			result = null;
			return false;
		}

		[NullableContext(1)]
		internal override JToken CloneToken([Nullable(2)] JsonCloneSettings settings)
		{
			return null;
		}

		[NullableContext(1)]
		public static JValue CreateComment([Nullable(2)] string value)
		{
			return null;
		}

		[NullableContext(1)]
		public static JValue CreateString([Nullable(2)] string value)
		{
			return null;
		}

		[NullableContext(1)]
		public static JValue CreateNull()
		{
			return null;
		}

		[NullableContext(1)]
		public static JValue CreateUndefined()
		{
			return null;
		}

		private static JTokenType GetValueType(JTokenType? current, object value)
		{
			return JTokenType.None;
		}

		private static JTokenType GetStringValueType(JTokenType? current)
		{
			return JTokenType.None;
		}

		[NullableContext(1)]
		public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
		}

		internal override int GetDeepHashCode()
		{
			return 0;
		}

		[NullableContext(1)]
		private static bool ValuesEquals(JValue v1, JValue v2)
		{
			return false;
		}

		public bool Equals(JValue other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		[NullableContext(1)]
		public string ToString(string format)
		{
			return null;
		}

		[NullableContext(1)]
		public string ToString([Nullable(2)] IFormatProvider formatProvider)
		{
			return null;
		}

		public string ToString(string format, IFormatProvider formatProvider)
		{
			return null;
		}

		[NullableContext(1)]
		protected override DynamicMetaObject GetMetaObject(Expression parameter)
		{
			return null;
		}

		int IComparable.CompareTo(object obj)
		{
			return 0;
		}

		public int CompareTo(JValue obj)
		{
			return 0;
		}

		TypeCode IConvertible.GetTypeCode()
		{
			return TypeCode.Empty;
		}

		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return false;
		}

		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0u;
		}

		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0uL;
		}

		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return default(decimal);
		}

		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return default(DateTime);
		}

		[NullableContext(1)]
		object IConvertible.ToType(Type conversionType, [Nullable(2)] IFormatProvider provider)
		{
			return null;
		}
	}
}
