using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Converters
{
	internal sealed class DefaultObjectConverter : ObjectConverter
	{
		public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		internal override bool OnTryRead(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options, [ScopedRef] ref ReadStack state, out object value)
		{
			value = null;
			return false;
		}
	}
}
