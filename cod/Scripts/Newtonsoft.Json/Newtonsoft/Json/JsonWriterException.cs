using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	[Serializable]
	[NullableContext(1)]
	[Nullable(0)]
	public class JsonWriterException : JsonException
	{
		[Nullable(2)]
		[CompilerGenerated]
		private readonly string _003CPath_003Ek__BackingField;

		[Nullable(2)]
		public string Path
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CPath_003Ek__BackingField;
			}
		}

		public JsonWriterException()
		{
		}

		public JsonWriterException(string message)
		{
		}

		public JsonWriterException(string message, Exception innerException)
		{
		}

		public JsonWriterException(SerializationInfo info, StreamingContext context)
		{
		}

		public JsonWriterException(string message, string path, [Nullable(2)] Exception innerException)
		{
		}

		internal static JsonWriterException Create(JsonWriter writer, string message, [Nullable(2)] Exception ex)
		{
			return null;
		}

		internal static JsonWriterException Create(string path, string message, [Nullable(2)] Exception ex)
		{
			return null;
		}
	}
}
