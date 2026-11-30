using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Analytics.Converters
{
	public class NullAsEmptyStringConverter : JsonConverter<string>
	{
		public override bool HandleNull
		{
			get
			{
				return false;
			}
		}

		public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return null;
		}

		public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
		{
		}
	}
}
