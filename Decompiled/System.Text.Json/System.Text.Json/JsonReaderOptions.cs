namespace System.Text.Json;

public struct JsonReaderOptions
{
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

	public bool AllowMultipleValues { get; }
}
