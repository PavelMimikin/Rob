namespace System.Text.Json;

internal struct JsonDocumentOptions
{
	internal const int DefaultMaxDepth = 64;

	private int _maxDepth;

	private JsonCommentHandling _commentHandling;

	public JsonCommentHandling CommentHandling
	{
		readonly get
		{
			return JsonCommentHandling.Disallow;
		}
		set
		{
		}
	}

	public int MaxDepth
	{
		readonly get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool AllowTrailingCommas { get; set; }

	internal JsonReaderOptions GetReaderOptions()
	{
		return default;
	}
}
