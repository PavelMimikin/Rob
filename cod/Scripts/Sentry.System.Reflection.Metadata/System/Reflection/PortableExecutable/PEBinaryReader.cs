using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	internal struct PEBinaryReader
	{
		private readonly long _startOffset;

		private readonly long _maxOffset;

		private readonly BinaryReader _reader;

		public int CurrentOffset
		{
			get
			{
				return 0;
			}
		}

		public PEBinaryReader(Stream stream, int size)
		{
			_startOffset = 0L;
			_maxOffset = 0L;
			_reader = null;
		}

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
}
