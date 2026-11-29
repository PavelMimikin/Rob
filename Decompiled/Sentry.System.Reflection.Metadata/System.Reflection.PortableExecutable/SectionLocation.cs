namespace System.Reflection.PortableExecutable;

internal readonly struct SectionLocation
{
	public int RelativeVirtualAddress { get; } = 0;

	public int PointerToRawData { get; } = 0;

	public SectionLocation(int relativeVirtualAddress, int pointerToRawData)
	{
	}
}
