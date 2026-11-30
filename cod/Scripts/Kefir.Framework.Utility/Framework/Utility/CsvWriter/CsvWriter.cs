using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Framework.Utility.CsvWriter
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	public struct CsvWriter
	{
		private const int _byteMaxLength = 3;

		private const int _shortMaxLength = 6;

		private const int _intMaxLength = 11;

		private const int _longMaxLength = 20;

		private const int _floatMaxLength = 16;

		private const int _doubleMaxLength = 24;

		private readonly IBufferWriter<byte> _writer;

		private bool _isFirst;

		public CsvWriter(IBufferWriter<byte> writer)
		{
			_writer = null;
			_isFirst = false;
		}

		public void Write(bool value)
		{
		}

		public void Write(byte value)
		{
		}

		public void Write(short value)
		{
		}

		public void Write(int value)
		{
		}

		public void Write(long value)
		{
		}

		public void Write(float value)
		{
		}

		public void Write(double value)
		{
		}

		public void Write(string value)
		{
		}

		public void EndRecord()
		{
		}

		private void AppendComma()
		{
		}

		[NullableContext(0)]
		private void WriteUtf8(ReadOnlySpan<char> chars)
		{
		}

		private void WriteAscii(string value)
		{
		}

		private void WriteAscii(char value)
		{
		}
	}
}
