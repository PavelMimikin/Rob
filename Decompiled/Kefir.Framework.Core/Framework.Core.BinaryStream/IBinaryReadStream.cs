using System;
using System.Diagnostics.CodeAnalysis;

namespace Framework.Core.BinaryStream;

public interface IBinaryReadStream
{
	int ReadBitsCount { get; }

	bool TryReadBool(out bool value);

	bool TryReadByte(out byte value, byte minValue, byte maxValue);

	bool TryReadByte(out byte value);

	bool TryReadShort(out short value, short minValue, short maxValue);

	bool TryReadShort(out short value);

	bool TryReadInt(out int value, int minValue, int maxValue);

	bool TryReadInt(out int value);

	bool TryReadLong(out long value, long minValue, long maxValue);

	bool TryReadLong(out long value);

	bool TryReadFloat(out float value);

	bool TryReadDouble(out double value);

	bool TryReadBytes(out ReadOnlySpan<byte> value, int maxLength);

	bool TryReadBytes(out ReadOnlySpan<byte> value);

	bool TryReadString([MaybeNullWhen(false)] out string value, int maxLength);

	bool TryReadString([MaybeNullWhen(false)] out string value);

	IBinaryReadStream GetPointer();
}
