using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;

namespace System.Text.Json
{
	[IsReadOnly]
	public struct JsonEncodedText : IEquatable<JsonEncodedText>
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

		private JsonEncodedText(byte[] utf8Value)
		{
			_utf8Value = null;
			_value = null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public static JsonEncodedText Encode(string value, [System.Runtime.CompilerServices.Nullable(2)] JavaScriptEncoder encoder = null)
		{
			return default(JsonEncodedText);
		}

		public static JsonEncodedText Encode(ReadOnlySpan<char> value, [System.Runtime.CompilerServices.Nullable(2)] JavaScriptEncoder encoder = null)
		{
			return default(JsonEncodedText);
		}

		private static JsonEncodedText TranscodeAndEncode(ReadOnlySpan<char> value, JavaScriptEncoder encoder)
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

		[System.Runtime.CompilerServices.NullableContext(2)]
		public override bool Equals([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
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
