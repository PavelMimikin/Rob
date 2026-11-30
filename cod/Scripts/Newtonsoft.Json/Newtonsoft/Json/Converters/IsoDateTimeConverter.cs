using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Converters
{
	[NullableContext(1)]
	[Nullable(0)]
	public class IsoDateTimeConverter : DateTimeConverterBase
	{
		private const string DefaultDateTimeFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";

		private DateTimeStyles _dateTimeStyles;

		[Nullable(2)]
		private string _dateTimeFormat;

		[Nullable(2)]
		private CultureInfo _culture;

		public DateTimeStyles DateTimeStyles
		{
			get
			{
				return DateTimeStyles.None;
			}
			set
			{
			}
		}

		[Nullable(2)]
		public string DateTimeFormat
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		public CultureInfo Culture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override void WriteJson(JsonWriter writer, [Nullable(2)] object value, JsonSerializer serializer)
		{
		}

		public override object ReadJson(JsonReader reader, Type objectType, [Nullable(2)] object existingValue, JsonSerializer serializer)
		{
			return null;
		}
	}
}
