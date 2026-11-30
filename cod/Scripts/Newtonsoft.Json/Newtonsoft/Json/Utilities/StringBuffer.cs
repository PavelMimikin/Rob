using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(2)]
	[Nullable(0)]
	internal struct StringBuffer
	{
		private char[] _buffer;

		private int _position;

		public int Position
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public char[] InternalBuffer
		{
			get
			{
				return null;
			}
		}

		public StringBuffer(IArrayPool<char> bufferPool, int initalSize)
		{
			_buffer = null;
			_position = 0;
		}

		[NullableContext(1)]
		private StringBuffer(char[] buffer)
		{
			_buffer = null;
			_position = 0;
		}

		public void Append(IArrayPool<char> bufferPool, char value)
		{
		}

		[NullableContext(1)]
		public void Append([Nullable(2)] IArrayPool<char> bufferPool, char[] buffer, int startIndex, int count)
		{
		}

		public void Clear(IArrayPool<char> bufferPool)
		{
		}

		private void EnsureSize(IArrayPool<char> bufferPool, int appendLength)
		{
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		[NullableContext(1)]
		public string ToString(int start, int length)
		{
			return null;
		}
	}
}
