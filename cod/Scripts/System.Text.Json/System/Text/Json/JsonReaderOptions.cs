using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	public struct JsonReaderOptions
	{
		private int _maxDepth;

		private JsonCommentHandling _commentHandling;

		[CompilerGenerated]
		private bool _003CAllowMultipleValues_003Ek__BackingField;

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

		public bool AllowMultipleValues
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CAllowMultipleValues_003Ek__BackingField;
			}
		}
	}
}
