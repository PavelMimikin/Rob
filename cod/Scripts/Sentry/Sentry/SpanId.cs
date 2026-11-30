using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	public struct SpanId : IEquatable<SpanId>, ISentryJsonSerializable
	{
		private const int ByteCount = 8;

		private const int HexCharsPerByte = 2;

		private const int HexCharCount = 16;

		private static readonly char[] HexChars;

		private static readonly RandomValuesFactory Random;

		private readonly long _value;

		public static readonly SpanId Empty;

		private long GetValue()
		{
			return 0L;
		}

		public SpanId(string value)
		{
			_value = 0L;
		}

		public SpanId(long value)
		{
			_value = 0L;
		}

		public bool Equals(SpanId other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}

		[NullableContext(0)]
		internal bool TryFormat(Span<char> destination)
		{
			return false;
		}

		[NullableContext(0)]
		internal bool TryWriteBytes(Span<byte> destination)
		{
			return false;
		}

		public static SpanId Create()
		{
			return default(SpanId);
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger _)
		{
		}

		public static SpanId Parse(string value)
		{
			return default(SpanId);
		}

		public static SpanId FromJson(JsonElement json)
		{
			return default(SpanId);
		}

		public static bool operator ==(SpanId left, SpanId right)
		{
			return false;
		}

		public static bool operator !=(SpanId left, SpanId right)
		{
			return false;
		}

		public static implicit operator string(SpanId id)
		{
			return null;
		}
	}
}
