using System;
using System.Runtime.CompilerServices;

namespace Framework.Core.BinaryStream
{
	public interface IBinaryWriteStream
	{
		void WriteBool(bool value);

		void WriteByte(byte value, byte minValue, byte maxValue);

		void WriteByte(byte value);

		void WriteShort(short value, short minValue, short maxValue);

		void WriteShort(short value);

		void WriteInt(int value, int minValue, int maxValue);

		void WriteInt(int value);

		void WriteLong(long value, long minValue, long maxValue);

		void WriteLong(long value);

		void WriteFloat(float value);

		void WriteDouble(double value);

		void WriteBytes(ReadOnlySpan<byte> value, int maxLength);

		void WriteBytes(ReadOnlySpan<byte> value);

		[System.Runtime.CompilerServices.NullableContext(1)]
		void WriteString(string value, int maxLength);

		[System.Runtime.CompilerServices.NullableContext(1)]
		void WriteString(string value);
	}
}
