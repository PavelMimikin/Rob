using System.Diagnostics;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal struct BlobReader
{
	private static readonly char[] s_nullCharArray;

	internal const int InvalidCompressedInteger = int.MaxValue;

	private readonly MemoryBlock _block = default;

	private unsafe readonly byte* _endPointer = null;

	private unsafe byte* _currentPointer = null;

	private static readonly uint[] s_corEncodeTokenArray;

	public unsafe byte* StartPointer => null;

	public unsafe byte* CurrentPointer => null;

	public int Length => 0;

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

	public int RemainingBytes => 0;

	public unsafe BlobReader(byte* buffer, int length)
	{
	}

	internal unsafe BlobReader(MemoryBlock block)
	{
	}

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

	internal MemoryBlock GetMemoryBlockAt(int offset, int length)
	{
		return default;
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
		return default;
	}

	public decimal ReadDecimal()
	{
		return 0m;
	}

	public DateTime ReadDateTime()
	{
		return default;
	}

	public SignatureHeader ReadSignatureHeader()
	{
		return default;
	}

	public int IndexOf(byte value)
	{
		return 0;
	}

	public string ReadUTF8(int byteCount)
	{
		return null;
	}

	public string ReadUTF16(int byteCount)
	{
		return null;
	}

	public byte[] ReadBytes(int byteCount)
	{
		return null;
	}

	public void ReadBytes(int byteCount, byte[] buffer, int bufferOffset)
	{
	}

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
		value = default;
		return false;
	}

	public int ReadCompressedInteger()
	{
		return 0;
	}

	public bool TryReadCompressedSignedInteger(out int value)
	{
		value = default;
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

	public string? ReadSerializedString()
	{
		return null;
	}

	public EntityHandle ReadTypeHandle()
	{
		return default;
	}

	public BlobHandle ReadBlobHandle()
	{
		return default;
	}

	public object? ReadConstant(ConstantTypeCode typeCode)
	{
		return null;
	}
}
