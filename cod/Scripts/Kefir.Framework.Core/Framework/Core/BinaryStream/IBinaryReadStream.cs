using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Framework.Core.BinaryStream
{
	[System.Runtime.CompilerServices.NullableContext(1)]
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

		[System.Runtime.CompilerServices.NullableContext(0)]
		bool TryReadBytes(out ReadOnlySpan<byte> value, int maxLength);

		[System.Runtime.CompilerServices.NullableContext(0)]
		bool TryReadBytes(out ReadOnlySpan<byte> value);

		bool TryReadString([MaybeNullWhen(false)] out string value, int maxLength);

		bool TryReadString([MaybeNullWhen(false)] out string value);

		IBinaryReadStream GetPointer();
	}
}
