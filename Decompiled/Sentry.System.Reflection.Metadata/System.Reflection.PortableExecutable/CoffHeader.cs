namespace System.Reflection.PortableExecutable;

internal sealed class CoffHeader
{
	internal const int Size = 20;

	public Machine Machine { get; }

	public short NumberOfSections { get; }

	public int TimeDateStamp { get; }

	public int PointerToSymbolTable { get; }

	public int NumberOfSymbols { get; }

	public short SizeOfOptionalHeader { get; }

	public Characteristics Characteristics { get; }

	internal CoffHeader(ref PEBinaryReader reader)
	{
	}
}
