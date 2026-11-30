using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[IsReadOnly]
	internal struct DirectoryEntry
	{
		public readonly int RelativeVirtualAddress;

		public readonly int Size;

		public DirectoryEntry(int relativeVirtualAddress, int size)
		{
			RelativeVirtualAddress = 0;
			Size = 0;
		}

		internal DirectoryEntry(ref System.Reflection.PortableExecutable.PEBinaryReader reader)
		{
			RelativeVirtualAddress = 0;
			Size = 0;
		}
	}
}
