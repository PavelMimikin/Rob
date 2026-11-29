namespace System.Text.Json;

internal struct JsonReaderState(JsonReaderOptions options = default(JsonReaderOptions))
{
	internal long _lineNumber = 0L;

	internal long _bytePositionInLine = 0L;

	internal bool _inObject = false;

	internal bool _isNotPrimitive = false;

	internal bool _valueIsEscaped = false;

	internal bool _trailingCommaBeforeComment = false;

	internal JsonTokenType _tokenType = JsonTokenType.None;

	internal JsonTokenType _previousTokenType = JsonTokenType.None;

	internal JsonReaderOptions _readerOptions = default;

	internal BitStack _bitStack = default;

	public JsonReaderOptions Options => default;
}
