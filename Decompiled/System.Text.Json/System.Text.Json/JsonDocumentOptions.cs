namespace System.Text.Json;

public struct JsonDocumentOptions
{
	private int _maxDepth;

	private JsonCommentHandling _commentHandling;

	private bool AllowDuplicateProperties__BackingField;

	public readonly JsonCommentHandling CommentHandling => JsonCommentHandling.Disallow;

	public readonly int MaxDepth => 0;

	public bool AllowTrailingCommas { get; set; }

	public bool AllowDuplicateProperties => AllowDuplicateProperties__BackingField;

	internal JsonReaderOptions GetReaderOptions()
	{
		return default;
	}
}
