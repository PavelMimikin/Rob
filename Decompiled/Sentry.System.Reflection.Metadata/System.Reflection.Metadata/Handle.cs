namespace System.Reflection.Metadata;

internal readonly struct Handle : IEquatable<Handle>
{
	private readonly int _value = 0;

	private readonly byte _vType = 0;

	public static readonly ModuleDefinitionHandle ModuleDefinition;

	public static readonly AssemblyDefinitionHandle AssemblyDefinition;

	internal int RowId => 0;

	internal int Offset => 0;

	internal uint EntityHandleType => 0u;

	internal uint Type => 0u;

	internal uint EntityHandleValue => 0u;

	internal uint SpecificEntityHandleValue => 0u;

	internal byte VType => 0;

	internal bool IsVirtual => false;

	internal bool IsHeapHandle => false;

	public HandleKind Kind => HandleKind.ModuleDefinition;

	public bool IsNil => false;

	internal bool IsEntityOrUserStringHandle => false;

	internal int Token => 0;

	internal static Handle FromVToken(uint vToken)
	{
		return default;
	}

	internal Handle(byte vType, int value)
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(Handle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(Handle left, Handle right)
	{
		return false;
	}

	public static bool operator !=(Handle left, Handle right)
	{
		return false;
	}

	internal static int Compare(Handle left, Handle right)
	{
		return 0;
	}
}
