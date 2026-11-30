using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Core.BinaryStream
{
	public class BinaryReadStream : IBinaryReadStream
	{
		private readonly ReadOnlyMemory<byte> _buffer;

		private readonly int _readBitsCountOffset;

		private int _curBytePos;

		private int _remainingSpaceInBitsBuffer;

		private ulong _bitsBuffer;

		public int ReadBitsCount
		{
			get
			{
				return 0;
			}
		}

		public BinaryReadStream(ReadOnlyMemory<byte> buffer)
		{
		}

		private BinaryReadStream(ReadOnlyMemory<byte> buffer, int curBytePos, int remainingSpaceInBitsBuffer, ulong bitsBuffer, int readBitsCountOffset)
		{
		}

		public bool TryReadBool(out bool value)
		{
			value = default(bool);
			return false;
		}

		public bool TryReadByte(out byte value, byte minValue, byte maxValue)
		{
			value = default(byte);
			return false;
		}

		public bool TryReadByte(out byte value)
		{
			value = default(byte);
			return false;
		}

		public bool TryReadShort(out short value, short minValue, short maxValue)
		{
			value = default(short);
			return false;
		}

		public bool TryReadShort(out short value)
		{
			value = default(short);
			return false;
		}

		public bool TryReadInt(out int value, int minValue, int maxValue)
		{
			value = default(int);
			return false;
		}

		public bool TryReadInt(out int value)
		{
			value = default(int);
			return false;
		}

		public bool TryReadLong(out long value, long minValue, long maxValue)
		{
			value = default(long);
			return false;
		}

		public bool TryReadLong(out long value)
		{
			value = default(long);
			return false;
		}

		public bool TryReadFloat(out float value)
		{
			value = default(float);
			return false;
		}

		public bool TryReadDouble(out double value)
		{
			value = default(double);
			return false;
		}

		public bool TryReadBytes(out ReadOnlySpan<byte> value, int maxLength)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			value = default(ReadOnlySpan<byte>);
			return false;
		}

		public bool TryReadBytes(out ReadOnlySpan<byte> value)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			value = default(ReadOnlySpan<byte>);
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryReadString([MaybeNullWhen(false)] out string value, int maxLength)
		{
			value = null;
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public bool TryReadString([MaybeNullWhen(false)] out string value)
		{
			value = null;
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		public IBinaryReadStream GetPointer()
		{
			return null;
		}

		private bool TryFillBitsBuffer(out int bitsBufferBitsLoaded)
		{
			bitsBufferBitsLoaded = default(int);
			return false;
		}

		private void FillBitsBufferFull()
		{
		}

		private bool TryFillBitsBufferPart(out int bitsBufferBytePos)
		{
			bitsBufferBytePos = default(int);
			return false;
		}

		private bool TryReadInternal(byte bitCount, out ulong value)
		{
			value = default(ulong);
			return false;
		}

		private static int CalculateReadBitsCount(int curBytePos, int remainingSpaceInBitsBuffer)
		{
			return 0;
		}
	}
}
