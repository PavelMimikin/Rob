using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Value.Stream;

namespace Framework.MessagePack.Stream
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class MessagePackStream : IStream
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

		private const byte _minimumFixedArray = 144;

		private const byte _array16 = 220;

		private const byte _array32 = 221;

		private const byte _minimumFixedMap = 128;

		private const byte _map16 = 222;

		private const byte _map32 = 223;

		private const byte _minimumFixedStr = 160;

		private const byte _str8 = 217;

		private const byte _str16 = 218;

		private const byte _str32 = 219;

		private const byte _bin8 = 196;

		private const byte _bin16 = 197;

		private const byte _bin32 = 198;

		private readonly IBufferWriter<byte> _buffer;

		public MessagePackStream(IBufferWriter<byte> buffer)
		{
		}

		public void Write(bool value)
		{
		}

		public void Write(short value)
		{
		}

		public void Write(int value)
		{
		}

		public void Write(long value)
		{
		}

		public void Write(byte value)
		{
		}

		public void Write(float value)
		{
		}

		public void Write(double value)
		{
		}

		public void Write(string value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public void Write(ReadOnlySpan<byte> value)
		{
		}

		public void BeginMap(uint capacity)
		{
		}

		public void EndMap()
		{
		}

		public void BeginList(uint capacity)
		{
		}

		public void EndList()
		{
		}

		public void WriteNull()
		{
		}

		private void PackInteger(long value)
		{
		}

		private void PackTinyInteger(long value)
		{
		}

		private void PackUInt8(long value)
		{
		}

		private void PackUInt16(long value)
		{
		}

		private void PackUInt32(long value)
		{
		}

		private void PackUInt64(long value)
		{
		}

		private void PackInt8(long value)
		{
		}

		private void PackInt16(long value)
		{
		}

		private void PackInt32(long value)
		{
		}

		private void PackInt64(long value)
		{
		}

		private void PackReal32(float value)
		{
		}

		private void PackReal64(double value)
		{
		}

		private void PackFixedStr(string value, int length)
		{
		}

		private void PackStr8(string value, int length)
		{
		}

		private void PackStr16(string value, int length)
		{
		}

		private void PackStr32(string value, int length)
		{
		}

		private void WriteUtf8(string value, int length)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		private void PackBin8(ReadOnlySpan<byte> value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		private void PackBin16(ReadOnlySpan<byte> value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		private void PackBin32(ReadOnlySpan<byte> value)
		{
		}

		private void PackArrayHeader(uint length)
		{
		}

		private void PackMapHeader(uint length)
		{
		}

		private void WriteBigEndian(ushort value)
		{
		}

		private void WriteBigEndian(uint value)
		{
		}

		private void WriteBigEndian(ulong value)
		{
		}

		private void WriteByte(byte value)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		private void WriteBytes(ReadOnlySpan<byte> value)
		{
		}
	}
}
