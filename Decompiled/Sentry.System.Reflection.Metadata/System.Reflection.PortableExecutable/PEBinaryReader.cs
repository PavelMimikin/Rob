using System.IO;

namespace System.Reflection.PortableExecutable;

internal readonly struct PEBinaryReader(Stream stream, int size)
{
	private readonly long _startOffset = 0L;

	private readonly long _maxOffset = 0L;

	private readonly BinaryReader _reader = null;

	public int CurrentOffset => 0;

	public void Seek(int offset)
	{
	}

	public byte[] ReadBytes(int count)
	{
		return null;
	}

	public byte ReadByte()
	{
		return 0;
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

	public ulong ReadUInt64()
	{
		return 0uL;
	}

	public string ReadNullPaddedUTF8(int byteCount)
	{
		return null;
	}

	private void CheckBounds(uint count)
	{
	}

	private void CheckBounds(long startPosition, int count)
	{
	}
}
