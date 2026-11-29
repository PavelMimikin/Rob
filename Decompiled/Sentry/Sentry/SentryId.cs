using System;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry;

public readonly struct SentryId(Guid guid) : IEquatable<SentryId>, ISentryJsonSerializable
{
	private const int HexCharsPerByte = 2;

	private static readonly int ByteCount;

	private static readonly int HexCharCount;

	private readonly Guid _guid = default;

	public static readonly SentryId Empty;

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

	public bool Equals(SentryId other)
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

	public static SentryId Create()
	{
		return default;
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static SentryId Parse(string value)
	{
		return default;
	}

	public static SentryId FromJson(JsonElement json)
	{
		return default;
	}

	public static bool operator ==(SentryId left, SentryId right)
	{
		return false;
	}

	public static bool operator !=(SentryId left, SentryId right)
	{
		return false;
	}

	public static implicit operator Guid(SentryId sentryId)
	{
		return default;
	}

	public static implicit operator SentryId(Guid guid)
	{
		return default;
	}
}
