using System;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Core.BinaryStream;

public class BinaryReadStream : IBinaryReadStream
{
	private readonly ReadOnlyMemory<byte> _buffer;

	private readonly int _readBitsCountOffset;

	private int _curBytePos;

	private int _remainingSpaceInBitsBuffer;

	private ulong _bitsBuffer;

	public int ReadBitsCount => 0;

	public BinaryReadStream(ReadOnlyMemory<byte> buffer)
	{
	}

	private BinaryReadStream(ReadOnlyMemory<byte> buffer, int curBytePos, int remainingSpaceInBitsBuffer, ulong bitsBuffer, int readBitsCountOffset)
	{
	}

	public bool TryReadBool(out bool value)
	{
		value = default;
		return false;
	}

	public bool TryReadByte(out byte value, byte minValue, byte maxValue)
	{
		value = default;
		return false;
	}

	public bool TryReadByte(out byte value)
	{
		value = default;
		return false;
	}

	public bool TryReadShort(out short value, short minValue, short maxValue)
	{
		value = default;
		return false;
	}

	public bool TryReadShort(out short value)
	{
		value = default;
		return false;
	}

	public bool TryReadInt(out int value, int minValue, int maxValue)
	{
		value = default;
		return false;
	}

	public bool TryReadInt(out int value)
	{
		value = default;
		return false;
	}

	public bool TryReadLong(out long value, long minValue, long maxValue)
	{
		value = default;
		return false;
	}

	public bool TryReadLong(out long value)
	{
		value = default;
		return false;
	}

	public bool TryReadFloat(out float value)
	{
		value = default;
		return false;
	}

	public bool TryReadDouble(out double value)
	{
		value = default;
		return false;
	}

	public bool TryReadBytes(out ReadOnlySpan<byte> value, int maxLength)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		value = default;
		return false;
	}

	public bool TryReadBytes(out ReadOnlySpan<byte> value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		value = default;
		return false;
	}

	public bool TryReadString([MaybeNullWhen(false)] out string value, int maxLength)
	{
		value = null;
		return false;
	}

	public bool TryReadString([MaybeNullWhen(false)] out string value)
	{
		value = null;
		return false;
	}

	public IBinaryReadStream GetPointer()
	{
		return null;
	}

	private bool TryFillBitsBuffer(out int bitsBufferBitsLoaded)
	{
		bitsBufferBitsLoaded = default;
		return false;
	}

	private void FillBitsBufferFull()
	{
	}

	private bool TryFillBitsBufferPart(out int bitsBufferBytePos)
	{
		bitsBufferBytePos = default;
		return false;
	}

	private bool TryReadInternal(byte bitCount, out ulong value)
	{
		value = default;
		return false;
	}

	private static int CalculateReadBitsCount(int curBytePos, int remainingSpaceInBitsBuffer)
	{
		return 0;
	}
}
