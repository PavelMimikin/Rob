using System.Runtime.InteropServices;

namespace Tripolygon.UModelerX.Runtime.MessagePack;

[StructLayout(LayoutKind.Explicit)]
internal struct Float32Bits
{
	[FieldOffset(0)]
	public readonly float Value = 0f;

	[FieldOffset(0)]
	public readonly byte Byte0 = 0;

	[FieldOffset(1)]
	public readonly byte Byte1 = 0;

	[FieldOffset(2)]
	public readonly byte Byte2 = 0;

	[FieldOffset(3)]
	public readonly byte Byte3 = 0;

	public Float32Bits(float value)
	{
	}

	public Float32Bits(byte[] bigEndianBytes, int offset)
	{
	}
}
