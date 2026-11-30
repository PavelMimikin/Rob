using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;

namespace System.Text.Json
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public struct JsonWriterOptions
	{
		private static readonly string s_alternateNewLine;

		private int _maxDepth;

		private int _optionsMask;

		[System.Runtime.CompilerServices.Nullable(2)]
		public JavaScriptEncoder Encoder
		{
			[IsReadOnly]
			[System.Runtime.CompilerServices.NullableContext(2)]
			get;
			[System.Runtime.CompilerServices.NullableContext(2)]
			set;
		}

		public bool Indented
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public char IndentCharacter
		{
			[IsReadOnly]
			get
			{
				return '\0';
			}
			set
			{
			}
		}

		public int IndentSize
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

		public bool SkipValidation
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string NewLine
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal bool IndentedOrNotSkipValidation
		{
			get
			{
				return false;
			}
		}

		private static int EncodeIndentSize(int value)
		{
			return 0;
		}
	}
}
