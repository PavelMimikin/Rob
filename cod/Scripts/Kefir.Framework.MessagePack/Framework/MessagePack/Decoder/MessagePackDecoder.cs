using System;
using System.Runtime.CompilerServices;
using Framework.Value.Decoder;
using Framework.Value.Values;

namespace Framework.MessagePack.Decoder
{
	public class MessagePackDecoder : Framework.Value.Decoder.Decoder
	{
		private const byte _nilValue = 192;

		private const byte _trueValue = 195;

		private const byte _falseValue = 194;

		private const byte _signedInt8 = 208;

		private const byte _unsignedInt8 = 204;

		private const byte _signedInt16 = 209;

		private const byte _unsignedInt16 = 205;

		private const byte _signedInt32 = 210;

		private const byte _unsignedInt32 = 206;

		private const byte _signedInt64 = 211;

		private const byte _unsignedInt64 = 207;

		private const byte _real32 = 202;

		private const byte _real64 = 203;

		private const byte _array16 = 220;

		private const byte _array32 = 221;

		private const byte _map16 = 222;

		private const byte _map32 = 223;

		private const byte _str8 = 217;

		private const byte _str16 = 218;

		private const byte _str32 = 219;

		private const byte _bin8 = 196;

		private const byte _bin16 = 197;

		private const byte _bin32 = 198;

		public override IValue Decode(ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Decode(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		private static IValue PositiveFixNum(int value)
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		private static IValue NegativeFixNum(int code)
		{
			return null;
		}

		private static IValue SignedInt8(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue SignedInt16(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue SignedInt32(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue SignedInt64(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue UnsignedInt8(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue UnsignedInt16(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue UnsignedInt32(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue UnsignedInt64(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Real32(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Real64(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Bin8(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Bin16(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Bin32(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Bin(ref ReadOnlySpan<byte> data, long length)
		{
			return null;
		}

		private static IValue Str8(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Str16(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Str32(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Str(ref ReadOnlySpan<byte> data, long length)
		{
			return null;
		}

		private static IValue Array16(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Array32(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Array(ref ReadOnlySpan<byte> data, long length)
		{
			return null;
		}

		private static IValue Map16(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Map32(ref ReadOnlySpan<byte> data)
		{
			return null;
		}

		private static IValue Map(ref ReadOnlySpan<byte> data, long length)
		{
			return null;
		}

		private static byte ReadByte(ref ReadOnlySpan<byte> data)
		{
			return 0;
		}

		private static ushort ReadUInt16(ref ReadOnlySpan<byte> data)
		{
			return 0;
		}

		private static uint ReadUInt32(ref ReadOnlySpan<byte> data)
		{
			return 0u;
		}

		private static ulong ReadUInt64(ref ReadOnlySpan<byte> data)
		{
			return 0uL;
		}

		private static ReadOnlySpan<byte> ReadBytes(ref ReadOnlySpan<byte> data, long length)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<byte>);
		}
	}
}
