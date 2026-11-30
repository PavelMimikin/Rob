using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	public struct JsonDocumentOptions
	{
		private int _maxDepth;

		private JsonCommentHandling _commentHandling;

		private bool AllowDuplicateProperties__BackingField;

		public JsonCommentHandling CommentHandling
		{
			[IsReadOnly]
			get
			{
				return JsonCommentHandling.Disallow;
			}
		}

		public int MaxDepth
		{
			[IsReadOnly]
			get
			{
				return 0;
			}
		}

		public bool AllowTrailingCommas
		{
			[IsReadOnly]
			get;
			set; }

		public bool AllowDuplicateProperties
		{
			get
			{
				return AllowDuplicateProperties__BackingField;
			}
		}

		internal JsonReaderOptions GetReaderOptions()
		{
			return default(JsonReaderOptions);
		}
	}
}
