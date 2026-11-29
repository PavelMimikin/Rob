namespace System.Reflection.PortableExecutable;

internal readonly struct SectionHeader
{
	internal const int NameSize = 8;

	internal const int Size = 40;

	public string Name { get; } = null;

	public int VirtualSize { get; } = 0;

	public int VirtualAddress { get; } = 0;

	public int SizeOfRawData { get; } = 0;

	public int PointerToRawData { get; } = 0;

	public int PointerToRelocations { get; } = 0;

	public int PointerToLineNumbers { get; } = 0;

	public ushort NumberOfRelocations { get; } = 0;

	public ushort NumberOfLineNumbers { get; } = 0;

	public SectionCharacteristics SectionCharacteristics { get; } = SectionCharacteristics.TypeReg;

	internal SectionHeader(ref PEBinaryReader reader)
	{
	}
}
