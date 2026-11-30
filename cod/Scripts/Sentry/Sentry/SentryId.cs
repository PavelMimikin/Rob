using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[IsReadOnly]
	public struct SentryId : IEquatable<SentryId>, ISentryJsonSerializable
	{
		private const int HexCharsPerByte = 2;

		private static readonly int ByteCount;

		private static readonly int HexCharCount;

		private readonly Guid _guid;

		public static readonly SentryId Empty;

		public SentryId(Guid guid)
		{
			_guid = default(Guid);
		}

		[NullableContext(1)]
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

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static SentryId Create()
		{
			return default(SentryId);
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SentryId Parse(string value)
		{
			return default(SentryId);
		}

		public static SentryId FromJson(JsonElement json)
		{
			return default(SentryId);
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
			return default(Guid);
		}

		public static implicit operator SentryId(Guid guid)
		{
			return default(SentryId);
		}
	}
}
