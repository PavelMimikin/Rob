using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;

namespace System.Text.Json
{
	[IsReadOnly]
	internal struct JsonEncodedText : IEquatable<JsonEncodedText>
	{
		internal readonly byte[] _utf8Value;

		internal readonly string _value;

		public ReadOnlySpan<byte> EncodedUtf8Bytes
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<byte>);
			}
		}

		[Nullable(1)]
		public string Value
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		private JsonEncodedText(byte[] utf8Value)
		{
			_utf8Value = null;
			_value = null;
		}

		[NullableContext(1)]
		public static JsonEncodedText Encode(string value, [Nullable(2)] JavaScriptEncoder encoder = null)
		{
			return default(JsonEncodedText);
		}

		public static JsonEncodedText Encode(ReadOnlySpan<char> value, [Nullable(2)] JavaScriptEncoder encoder = null)
		{
			return default(JsonEncodedText);
		}

		private static JsonEncodedText TranscodeAndEncode(ReadOnlySpan<char> value, JavaScriptEncoder encoder)
		{
			return default(JsonEncodedText);
		}

		public static JsonEncodedText Encode(ReadOnlySpan<byte> utf8Value, [Nullable(2)] JavaScriptEncoder encoder = null)
		{
			return default(JsonEncodedText);
		}

		private static JsonEncodedText EncodeHelper(ReadOnlySpan<byte> utf8Value, JavaScriptEncoder encoder)
		{
			return default(JsonEncodedText);
		}

		public bool Equals(JsonEncodedText other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals([NotNullWhen(true)] object obj)
		{
			return false;
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
