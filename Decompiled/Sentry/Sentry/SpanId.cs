using System;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry;

public readonly struct SpanId : IEquatable<SpanId>, ISentryJsonSerializable
{
	private const int ByteCount = 8;

	private const int HexCharsPerByte = 2;

	private const int HexCharCount = 16;

	private static readonly char[] HexChars;

	private static readonly RandomValuesFactory Random;

	private readonly long _value = 0L;

	public static readonly SpanId Empty;

	private long GetValue()
	{
		return 0L;
	}

	public SpanId(string value)
	{
	}

	public SpanId(long value)
	{
	}

	public bool Equals(SpanId other)
	{
		return false;
	}

	public override bool Equals(object? obj)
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

	internal bool TryFormat(Span<char> destination)
	{
		return false;
	}

	internal bool TryWriteBytes(Span<byte> destination)
	{
		return false;
	}

	public static SpanId Create()
	{
		return default;
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? _)
	{
	}

	public static SpanId Parse(string value)
	{
		return default;
	}

	public static SpanId FromJson(JsonElement json)
	{
		return default;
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
