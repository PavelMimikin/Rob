using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;

namespace System.Text.Json
{
	[NullableContext(2)]
	[Nullable(0)]
	internal struct JsonWriterOptions
	{
		internal const int DefaultMaxDepth = 1000;

		private int _maxDepth;

		private int _optionsMask;

		private const int IndentBit = 1;

		private const int SkipValidationBit = 2;

		public JavaScriptEncoder Encoder
		{
			[IsReadOnly]
			get;
			set; }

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

		internal bool IndentedOrNotSkipValidation
		{
			get
			{
				return false;
			}
		}
	}
}
