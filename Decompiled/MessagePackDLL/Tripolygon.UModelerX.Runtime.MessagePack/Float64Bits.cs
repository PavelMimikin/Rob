using System.Runtime.InteropServices;

namespace Tripolygon.UModelerX.Runtime.MessagePack;

[StructLayout(LayoutKind.Explicit)]
internal struct Float64Bits
{
	[FieldOffset(0)]
	public readonly double Value = 0.0;

	[FieldOffset(0)]
	public readonly byte Byte0 = 0;

	[FieldOffset(1)]
	public readonly byte Byte1 = 0;

	[FieldOffset(2)]
	public readonly byte Byte2 = 0;

	[FieldOffset(3)]
	public readonly byte Byte3 = 0;

	[FieldOffset(4)]
	public readonly byte Byte4 = 0;

	[FieldOffset(5)]
	public readonly byte Byte5 = 0;

	[FieldOffset(6)]
	public readonly byte Byte6 = 0;

	[FieldOffset(7)]
	public readonly byte Byte7 = 0;

	public Float64Bits(double value)
	{
	}

	public Float64Bits(byte[] bigEndianBytes, int offset)
	{
	}
}
