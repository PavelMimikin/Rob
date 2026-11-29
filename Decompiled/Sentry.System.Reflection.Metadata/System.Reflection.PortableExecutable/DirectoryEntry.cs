namespace System.Reflection.PortableExecutable;

internal readonly struct DirectoryEntry
{
	public readonly int RelativeVirtualAddress = 0;

	public readonly int Size = 0;

	public DirectoryEntry(int relativeVirtualAddress, int size)
	{
	}

	internal DirectoryEntry(ref PEBinaryReader reader)
	{
	}
}
