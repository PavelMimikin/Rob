using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sentry.Internal.JsonConverters
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class IntPtrNullableJsonConverter : JsonConverter<IntPtr?>
	{
		public override IntPtr? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		public override void Write(Utf8JsonWriter writer, IntPtr? value, JsonSerializerOptions options)
		{
		}
	}
}
