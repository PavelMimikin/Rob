using System.Runtime.Serialization;

namespace System.Text.Json
{
	[Serializable]
	internal sealed class JsonReaderException : JsonException
	{
		public JsonReaderException(string message, long lineNumber, long bytePositionInLine)
			: base(null, null, null, null, null)
		{
		}

		private JsonReaderException(SerializationInfo info, StreamingContext context)
			: base(null, null, null, null, null)
		{
		}
	}
}
