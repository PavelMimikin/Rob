using System.Runtime.Serialization;

namespace System.Text.Json;

[Serializable]
internal class JsonException : Exception
{
	internal string? _message;

	internal bool AppendPathInformation { get; set; }

	public long? LineNumber { get; internal set; }

	public long? BytePositionInLine { get; internal set; }

	public string? Path { get; internal set; }

	public override string Message => null;

	public JsonException(string? message, string? path, long? lineNumber, long? bytePositionInLine, Exception? innerException)
	{
	}

	public JsonException(string? message, string? path, long? lineNumber, long? bytePositionInLine)
	{
	}

	public JsonException(string? message, Exception? innerException)
	{
	}

	public JsonException(string? message)
	{
	}

	public JsonException()
	{
	}

	protected JsonException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal void SetMessage(string? message)
	{
	}
}
