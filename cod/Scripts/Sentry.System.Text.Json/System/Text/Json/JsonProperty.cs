using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal struct JsonProperty
	{
		[CompilerGenerated]
		private readonly JsonElement _003CValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003C_name_003Ek__BackingField;

		public JsonElement Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		private string _name
		{
			[CompilerGenerated]
			get
			{
				return _003C_name_003Ek__BackingField;
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private string DebuggerDisplay
		{
			get
			{
				return null;
			}
		}

		internal JsonProperty(JsonElement value, string name = null)
		{
			_003CValue_003Ek__BackingField = default(JsonElement);
			_003C_name_003Ek__BackingField = null;
		}

		[NullableContext(2)]
		public bool NameEquals(string text)
		{
			return false;
		}

		[NullableContext(0)]
		public bool NameEquals(ReadOnlySpan<byte> utf8Text)
		{
			return false;
		}

		[NullableContext(0)]
		public bool NameEquals(ReadOnlySpan<char> text)
		{
			return false;
		}

		internal bool EscapedNameEquals(ReadOnlySpan<byte> utf8Text)
		{
			return false;
		}

		public void WriteTo(Utf8JsonWriter writer)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
