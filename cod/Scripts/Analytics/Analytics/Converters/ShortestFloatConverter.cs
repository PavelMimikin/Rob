using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Analytics.Converters
{
	public class ShortestFloatConverter : JsonConverter<float>
	{
		public override float Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return 0f;
		}

		public override void Write(Utf8JsonWriter writer, float value, JsonSerializerOptions options)
		{
		}
	}
}
