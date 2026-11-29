namespace System.Reflection.Metadata;

internal readonly struct TypeLayout(int size, int packingSize)
{
	private readonly int _size = 0;

	private readonly int _packingSize = 0;

	public int Size => 0;

	public int PackingSize => 0;

	public bool IsDefault => false;
}
