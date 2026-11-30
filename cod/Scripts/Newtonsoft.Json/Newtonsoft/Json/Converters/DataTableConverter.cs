using System;
using System.Data;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(1)]
	[Nullable(0)]
	public class DataTableConverter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, [Nullable(2)] object value, JsonSerializer serializer)
		{
		}

		public override object ReadJson(JsonReader reader, Type objectType, [Nullable(2)] object existingValue, JsonSerializer serializer)
		{
			return null;
		}

		private static void CreateRow(JsonReader reader, DataTable dt, JsonSerializer serializer)
		{
		}

		private static Type GetColumnDataType(JsonReader reader)
		{
			return null;
		}

		public override bool CanConvert(Type valueType)
		{
			return false;
		}
	}
}
