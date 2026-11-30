using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct StringReference
	{
		private readonly char[] _chars;

		private readonly int _startIndex;

		private readonly int _length;

		public char this[int i]
		{
			get
			{
				return '\0';
			}
		}

		public char[] Chars
		{
			get
			{
				return null;
			}
		}

		public int StartIndex
		{
			get
			{
				return 0;
			}
		}

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public StringReference(char[] chars, int startIndex, int length)
		{
			_chars = null;
			_startIndex = 0;
			_length = 0;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
