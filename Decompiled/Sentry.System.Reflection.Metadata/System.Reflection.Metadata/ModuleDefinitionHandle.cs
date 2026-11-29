namespace System.Reflection.Metadata;

internal readonly struct ModuleDefinitionHandle : IEquatable<ModuleDefinitionHandle>
{
	private const uint tokenType = 0u;

	private const byte tokenTypeSmall = 0;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	internal ModuleDefinitionHandle(int rowId)
	{
	}

	internal static ModuleDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(ModuleDefinitionHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(ModuleDefinitionHandle handle)
	{
		return default;
	}

	public static explicit operator ModuleDefinitionHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator ModuleDefinitionHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(ModuleDefinitionHandle left, ModuleDefinitionHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ModuleDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(ModuleDefinitionHandle left, ModuleDefinitionHandle right)
	{
		return false;
	}
}
