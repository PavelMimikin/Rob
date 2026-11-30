using System.Collections.Immutable;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	internal struct BlobWriter
	{
		private readonly byte[] _buffer;

		private readonly int _start;

		private readonly int _end;

		private int _position;

		internal bool IsDefault
		{
			get
			{
				return false;
			}
		}

		public int Offset
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public int RemainingBytes
		{
			get
			{
				return 0;
			}
		}

		public Blob Blob
		{
			get
			{
				return default(Blob);
			}
		}

		public BlobWriter(int size)
		{
			_buffer = null;
			_start = 0;
			_end = 0;
			_position = 0;
		}

		public BlobWriter(byte[] buffer)
		{
			_buffer = null;
			_start = 0;
			_end = 0;
			_position = 0;
		}

		public BlobWriter(Blob blob)
		{
			_buffer = null;
			_start = 0;
			_end = 0;
			_position = 0;
		}

		public BlobWriter(byte[] buffer, int start, int count)
		{
			_buffer = null;
			_start = 0;
			_end = 0;
			_position = 0;
		}

		public bool ContentEquals(BlobWriter other)
		{
			return false;
		}

		public byte[] ToArray()
		{
			return null;
		}

		public byte[] ToArray(int start, int byteCount)
		{
			return null;
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<byte> ToImmutableArray()
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<byte> ToImmutableArray(int start, int byteCount)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		private int Advance(int value)
		{
			return 0;
		}

		public void WriteBytes(byte value, int byteCount)
		{
		}

		[NullableContext(0)]
		public unsafe void WriteBytes(byte* buffer, int byteCount)
		{
		}

		private unsafe void WriteBytesUnchecked(byte* buffer, int byteCount)
		{
		}

		public void WriteBytes(BlobBuilder source)
		{
		}

		public int WriteBytes(Stream source, int byteCount)
		{
			return 0;
		}

		[NullableContext(0)]
		public void WriteBytes(System.Collections.Immutable.ImmutableArray<byte> buffer)
		{
		}

		[NullableContext(0)]
		public void WriteBytes(System.Collections.Immutable.ImmutableArray<byte> buffer, int start, int byteCount)
		{
		}

		public void WriteBytes(byte[] buffer)
		{
		}

		public void WriteBytes(byte[] buffer, int start, int byteCount)
		{
		}

		public void PadTo(int offset)
		{
		}

		public void Align(int alignment)
		{
		}

		public void WriteBoolean(bool value)
		{
		}

		public void WriteByte(byte value)
		{
		}

		public void WriteSByte(sbyte value)
		{
		}

		public void WriteDouble(double value)
		{
		}

		public void WriteSingle(float value)
		{
		}

		public void WriteInt16(short value)
		{
		}

		public void WriteUInt16(ushort value)
		{
		}

		public void WriteInt16BE(short value)
		{
		}

		public void WriteUInt16BE(ushort value)
		{
		}

		public void WriteInt32BE(int value)
		{
		}

		public void WriteUInt32BE(uint value)
		{
		}

		public void WriteInt32(int value)
		{
		}

		public void WriteUInt32(uint value)
		{
		}

		public void WriteInt64(long value)
		{
		}

		public void WriteUInt64(ulong value)
		{
		}

		public void WriteDecimal(decimal value)
		{
		}

		public void WriteGuid(Guid value)
		{
		}

		public void WriteDateTime(DateTime value)
		{
		}

		public void WriteReference(int reference, bool isSmall)
		{
		}

		public void WriteUTF16(char[] value)
		{
		}

		public void WriteUTF16(string value)
		{
		}

		[NullableContext(2)]
		public void WriteSerializedString(string str)
		{
		}

		public void WriteUserString(string value)
		{
		}

		public void WriteUTF8(string value, bool allowUnpairedSurrogates)
		{
		}

		private void WriteUTF8(string str, int start, int length, bool allowUnpairedSurrogates, bool prependSize)
		{
		}

		public void WriteCompressedSignedInteger(int value)
		{
		}

		public void WriteCompressedInteger(int value)
		{
		}

		[NullableContext(2)]
		public void WriteConstant(object value)
		{
		}

		public void Clear()
		{
		}
	}
}
