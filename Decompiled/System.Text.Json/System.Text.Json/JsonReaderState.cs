namespace System.Text.Json;

public readonly struct JsonReaderState
{
	internal readonly long _lineNumber = 0L;

	internal readonly long _bytePositionInLine = 0L;

	internal readonly bool _inObject = false;

	internal readonly bool _isNotPrimitive = false;

	internal readonly bool _valueIsEscaped = false;

	internal readonly bool _trailingCommaBeforeComment = false;

	internal readonly JsonTokenType _tokenType = JsonTokenType.None;

	internal readonly JsonTokenType _previousTokenType = JsonTokenType.None;

	internal readonly JsonReaderOptions _readerOptions = default;

	internal readonly BitStack _bitStack = default;

	public JsonReaderOptions Options => default;

	public JsonReaderState(JsonReaderOptions options = default(JsonReaderOptions))
	{
	}

	internal JsonReaderState(long lineNumber, long bytePositionInLine, bool inObject, bool isNotPrimitive, bool valueIsEscaped, bool trailingCommaBeforeComment, JsonTokenType tokenType, JsonTokenType previousTokenType, JsonReaderOptions readerOptions, BitStack bitStack)
	{
	}
}
