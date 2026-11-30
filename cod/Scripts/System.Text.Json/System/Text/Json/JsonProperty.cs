using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[IsReadOnly]
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	public struct JsonProperty
	{
		[CompilerGenerated]
		private readonly JsonElement _003CValue_003Ek__BackingField;

		public JsonElement Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
		}

		internal JsonProperty(JsonElement value)
		{
			_003CValue_003Ek__BackingField = default(JsonElement);
		}

		internal bool EscapedNameEquals(ReadOnlySpan<byte> utf8Text)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
