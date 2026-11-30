using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Text.Json
{
	[Serializable]
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class JsonException : Exception
	{
		internal string _message;

		internal bool AppendPathInformation { get; set; }

		public long? LineNumber { get; internal set; }

		public long? BytePositionInLine { get; internal set; }

		public string Path { get; internal set; }

		[System.Runtime.CompilerServices.Nullable(1)]
		public override string Message
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			get
			{
				return null;
			}
		}

		public JsonException(string message, string path, long? lineNumber, long? bytePositionInLine, Exception innerException)
		{
		}

		public JsonException(string message, string path, long? lineNumber, long? bytePositionInLine)
		{
		}

		public JsonException(string message, Exception innerException)
		{
		}

		public JsonException(string message)
		{
		}

		public JsonException()
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		protected JsonException(SerializationInfo info, StreamingContext context)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		internal void SetMessage(string message)
		{
		}
	}
}
