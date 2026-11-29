using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Unity.Burst.Intrinsics;

[StructLayout(LayoutKind.Explicit)]
[DebuggerTypeProxy(typeof(V128DebugView))]
public struct v128
{
	[FieldOffset(0)]
	public byte Byte0 = 0;

	[FieldOffset(1)]
	public byte Byte1 = 0;

	[FieldOffset(2)]
	public byte Byte2 = 0;

	[FieldOffset(3)]
	public byte Byte3 = 0;

	[FieldOffset(4)]
	public byte Byte4 = 0;

	[FieldOffset(5)]
	public byte Byte5 = 0;

	[FieldOffset(6)]
	public byte Byte6 = 0;

	[FieldOffset(7)]
	public byte Byte7 = 0;

	[FieldOffset(8)]
	public byte Byte8 = 0;

	[FieldOffset(9)]
	public byte Byte9 = 0;

	[FieldOffset(10)]
	public byte Byte10 = 0;

	[FieldOffset(11)]
	public byte Byte11 = 0;

	[FieldOffset(12)]
	public byte Byte12 = 0;

	[FieldOffset(13)]
	public byte Byte13 = 0;

	[FieldOffset(14)]
	public byte Byte14 = 0;

	[FieldOffset(15)]
	public byte Byte15 = 0;

	[FieldOffset(0)]
	public sbyte SByte0 = 0;

	[FieldOffset(1)]
	public sbyte SByte1 = 0;

	[FieldOffset(2)]
	public sbyte SByte2 = 0;

	[FieldOffset(3)]
	public sbyte SByte3 = 0;

	[FieldOffset(4)]
	public sbyte SByte4 = 0;

	[FieldOffset(5)]
	public sbyte SByte5 = 0;

	[FieldOffset(6)]
	public sbyte SByte6 = 0;

	[FieldOffset(7)]
	public sbyte SByte7 = 0;

	[FieldOffset(8)]
	public sbyte SByte8 = 0;

	[FieldOffset(9)]
	public sbyte SByte9 = 0;

	[FieldOffset(10)]
	public sbyte SByte10 = 0;

	[FieldOffset(11)]
	public sbyte SByte11 = 0;

	[FieldOffset(12)]
	public sbyte SByte12 = 0;

	[FieldOffset(13)]
	public sbyte SByte13 = 0;

	[FieldOffset(14)]
	public sbyte SByte14 = 0;

	[FieldOffset(15)]
	public sbyte SByte15 = 0;

	[FieldOffset(0)]
	public ushort UShort0 = 0;

	[FieldOffset(2)]
	public ushort UShort1 = 0;

	[FieldOffset(4)]
	public ushort UShort2 = 0;

	[FieldOffset(6)]
	public ushort UShort3 = 0;

	[FieldOffset(8)]
	public ushort UShort4 = 0;

	[FieldOffset(10)]
	public ushort UShort5 = 0;

	[FieldOffset(12)]
	public ushort UShort6 = 0;

	[FieldOffset(14)]
	public ushort UShort7 = 0;

	[FieldOffset(0)]
	public short SShort0 = 0;

	[FieldOffset(2)]
	public short SShort1 = 0;

	[FieldOffset(4)]
	public short SShort2 = 0;

	[FieldOffset(6)]
	public short SShort3 = 0;

	[FieldOffset(8)]
	public short SShort4 = 0;

	[FieldOffset(10)]
	public short SShort5 = 0;

	[FieldOffset(12)]
	public short SShort6 = 0;

	[FieldOffset(14)]
	public short SShort7 = 0;

	[FieldOffset(0)]
	public uint UInt0 = 0u;

	[FieldOffset(4)]
	public uint UInt1 = 0u;

	[FieldOffset(8)]
	public uint UInt2 = 0u;

	[FieldOffset(12)]
	public uint UInt3 = 0u;

	[FieldOffset(0)]
	public int SInt0 = 0;

	[FieldOffset(4)]
	public int SInt1 = 0;

	[FieldOffset(8)]
	public int SInt2 = 0;

	[FieldOffset(12)]
	public int SInt3 = 0;

	[FieldOffset(0)]
	public ulong ULong0 = 0uL;

	[FieldOffset(8)]
	public ulong ULong1 = 0uL;

	[FieldOffset(0)]
	public long SLong0 = 0L;

	[FieldOffset(8)]
	public long SLong1 = 0L;

	[FieldOffset(0)]
	public float Float0 = 0f;

	[FieldOffset(4)]
	public float Float1 = 0f;

	[FieldOffset(8)]
	public float Float2 = 0f;

	[FieldOffset(12)]
	public float Float3 = 0f;

	[FieldOffset(0)]
	public double Double0 = 0.0;

	[FieldOffset(8)]
	public double Double1 = 0.0;

	[FieldOffset(0)]
	public v64 Lo64 = default;

	[FieldOffset(8)]
	public v64 Hi64 = default;

	public v128(byte b)
	{
	}

	public v128(byte a, byte b, byte c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k, byte l, byte m, byte n, byte o, byte p)
	{
	}

	public v128(sbyte b)
	{
	}

	public v128(sbyte a, sbyte b, sbyte c, sbyte d, sbyte e, sbyte f, sbyte g, sbyte h, sbyte i, sbyte j, sbyte k, sbyte l, sbyte m, sbyte n, sbyte o, sbyte p)
	{
	}

	public v128(short v)
	{
	}

	public v128(short a, short b, short c, short d, short e, short f, short g, short h)
	{
	}

	public v128(ushort v)
	{
	}

	public v128(ushort a, ushort b, ushort c, ushort d, ushort e, ushort f, ushort g, ushort h)
	{
	}

	public v128(int v)
	{
	}

	public v128(int a, int b, int c, int d)
	{
	}

	public v128(uint v)
	{
	}

	public v128(uint a, uint b, uint c, uint d)
	{
	}

	public v128(float f)
	{
	}

	public v128(float a, float b, float c, float d)
	{
	}

	public v128(double f)
	{
	}

	public v128(double a, double b)
	{
	}

	public v128(long f)
	{
	}

	public v128(long a, long b)
	{
	}

	public v128(ulong f)
	{
	}

	public v128(ulong a, ulong b)
	{
	}

	public v128(v64 lo, v64 hi)
	{
	}
}
