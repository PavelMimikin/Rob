using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	internal struct JsonDocumentOptions
	{
		internal const int DefaultMaxDepth = 64;

		private int _maxDepth;

		private JsonCommentHandling _commentHandling;

		public JsonCommentHandling CommentHandling
		{
			[IsReadOnly]
			get
			{
				return JsonCommentHandling.Disallow;
			}
			set
			{
			}
		}

		public int MaxDepth
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool AllowTrailingCommas
		{
			[IsReadOnly]
			get;
			set; }

		internal JsonReaderOptions GetReaderOptions()
		{
			return default(JsonReaderOptions);
		}
	}
}
