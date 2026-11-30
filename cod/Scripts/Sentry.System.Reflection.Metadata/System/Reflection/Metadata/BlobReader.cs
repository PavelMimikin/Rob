using System.Diagnostics;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
	internal struct BlobReader
	{
		private static readonly char[] s_nullCharArray;

		internal const int InvalidCompressedInteger = int.MaxValue;

		private readonly System.Reflection.Internal.MemoryBlock _block;

		private unsafe readonly byte* _endPointer;

		private unsafe byte* _currentPointer;

		private static readonly uint[] s_corEncodeTokenArray;

		public unsafe byte* StartPointer
		{
			get
			{
				return null;
			}
		}

		public unsafe byte* CurrentPointer
		{
			get
			{
				return null;
			}
		}

		public int Length
		{
			get
			{
				return 0;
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

		public int RemainingBytes
		{
			get
			{
				return 0;
			}
		}

		public unsafe BlobReader(byte* buffer, int length)
		{
			_block = default(System.Reflection.Internal.MemoryBlock);
			_endPointer = null;
			_currentPointer = null;
		}

		internal unsafe BlobReader(System.Reflection.Internal.MemoryBlock block)
		{
			_block = default(System.Reflection.Internal.MemoryBlock);
			_endPointer = null;
			_currentPointer = null;
		}

		[NullableContext(1)]
		internal string GetDebuggerDisplay()
		{
			return null;
		}

		public void Reset()
		{
		}

		public void Align(byte alignment)
		{
		}

		internal bool TryAlign(byte alignment)
		{
			return false;
		}

		internal System.Reflection.Internal.MemoryBlock GetMemoryBlockAt(int offset, int length)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void CheckBounds(int offset, int byteCount)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void CheckBounds(int byteCount)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe byte* GetCurrentPointerAndAdvance(int length)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe byte* GetCurrentPointerAndAdvance1()
		{
			return null;
		}

		public bool ReadBoolean()
		{
			return false;
		}

		public sbyte ReadSByte()
		{
			return 0;
		}

		public byte ReadByte()
		{
			return 0;
		}

		public char ReadChar()
		{
			return '\0';
		}

		public short ReadInt16()
		{
			return 0;
		}

		public ushort ReadUInt16()
		{
			return 0;
		}

		public int ReadInt32()
		{
			return 0;
		}

		public uint ReadUInt32()
		{
			return 0u;
		}

		public long ReadInt64()
		{
			return 0L;
		}

		public ulong ReadUInt64()
		{
			return 0uL;
		}

		public float ReadSingle()
		{
			return 0f;
		}

		public double ReadDouble()
		{
			return 0.0;
		}

		public Guid ReadGuid()
		{
			return default(Guid);
		}

		public decimal ReadDecimal()
		{
			return default(decimal);
		}

		public DateTime ReadDateTime()
		{
			return default(DateTime);
		}

		public SignatureHeader ReadSignatureHeader()
		{
			return default(SignatureHeader);
		}

		public int IndexOf(byte value)
		{
			return 0;
		}

		[NullableContext(1)]
		public string ReadUTF8(int byteCount)
		{
			return null;
		}

		[NullableContext(1)]
		public string ReadUTF16(int byteCount)
		{
			return null;
		}

		[NullableContext(1)]
		public byte[] ReadBytes(int byteCount)
		{
			return null;
		}

		[NullableContext(1)]
		public void ReadBytes(int byteCount, byte[] buffer, int bufferOffset)
		{
		}

		[NullableContext(1)]
		internal string ReadUtf8NullTerminated()
		{
			return null;
		}

		private int ReadCompressedIntegerOrInvalid()
		{
			return 0;
		}

		public bool TryReadCompressedInteger(out int value)
		{
			value = default(int);
			return false;
		}

		public int ReadCompressedInteger()
		{
			return 0;
		}

		public bool TryReadCompressedSignedInteger(out int value)
		{
			value = default(int);
			return false;
		}

		public int ReadCompressedSignedInteger()
		{
			return 0;
		}

		public SerializationTypeCode ReadSerializationTypeCode()
		{
			return SerializationTypeCode.Invalid;
		}

		public SignatureTypeCode ReadSignatureTypeCode()
		{
			return SignatureTypeCode.Invalid;
		}

		[NullableContext(2)]
		public string ReadSerializedString()
		{
			return null;
		}

		public EntityHandle ReadTypeHandle()
		{
			return default(EntityHandle);
		}

		public System.Reflection.Metadata.BlobHandle ReadBlobHandle()
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		[NullableContext(2)]
		public object ReadConstant(ConstantTypeCode typeCode)
		{
			return null;
		}
	}
}
