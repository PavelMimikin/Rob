namespace System.Reflection.Metadata;

internal readonly struct AssemblyDefinitionHandle : IEquatable<AssemblyDefinitionHandle>
{
	private const uint tokenType = 536870912u;

	private const byte tokenTypeSmall = 32;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	internal AssemblyDefinitionHandle(int rowId)
	{
	}

	internal static AssemblyDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(AssemblyDefinitionHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(AssemblyDefinitionHandle handle)
	{
		return default;
	}

	public static explicit operator AssemblyDefinitionHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator AssemblyDefinitionHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(AssemblyDefinitionHandle left, AssemblyDefinitionHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(AssemblyDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(AssemblyDefinitionHandle left, AssemblyDefinitionHandle right)
	{
		return false;
	}
}
