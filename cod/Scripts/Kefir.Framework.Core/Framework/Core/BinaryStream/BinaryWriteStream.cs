using System;
using System.Runtime.CompilerServices;
using Framework.Core.BufferProvider;

namespace Framework.Core.BinaryStream
{
	public abstract class BinaryWriteStream : IBinaryWriteStream
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		private readonly IBufferProvider<byte> _bufferProvider;

		private int _curBitsBufferBytePos;

		private int _curBytePos;

		private int _curBitPos;

		private ulong _bitsBuffer;

		[System.Runtime.CompilerServices.NullableContext(1)]
		protected BinaryWriteStream(IBufferProvider<byte> bufferProvider)
		{
		}

		public void WriteBool(bool value)
		{
		}

		public void WriteByte(byte value, byte minValue, byte maxValue)
		{
		}

		public void WriteByte(byte value)
		{
		}

		public void WriteShort(short value, short minValue, short maxValue)
		{
		}

		public void WriteShort(short value)
		{
		}

		public void WriteInt(int value, int minValue, int maxValue)
		{
		}

		public void WriteInt(int value)
		{
		}

		public void WriteLong(long value, long minValue, long maxValue)
		{
		}

		public void WriteLong(long value)
		{
		}

		public void WriteFloat(float value)
		{
		}

		public void WriteDouble(double value)
		{
		}

		public void WriteBytes(ReadOnlySpan<byte> value, int maxLength)
		{
		}

		public void WriteBytes(ReadOnlySpan<byte> value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public void WriteString(string value, int maxLength)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public void WriteString(string value)
		{
		}

		private int GetByteLength()
		{
			return 0;
		}

		protected void Flush()
		{
		}

		protected void Reset()
		{
		}

		private void WriteBitsBufferTail(Span<byte> destination)
		{
		}

		private static int NeedToWriteBitsBufferByteCount(int bitCount)
		{
			return 0;
		}

		private void WriteInternal(ulong value, byte bitCount)
		{
		}

		private void WriteBitsBufferToStreamBuffer()
		{
		}
	}
}
