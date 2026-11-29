namespace System.Reflection.Metadata;

internal readonly struct ModuleReferenceHandle : IEquatable<ModuleReferenceHandle>
{
	private const uint tokenType = 436207616u;

	private const byte tokenTypeSmall = 26;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private ModuleReferenceHandle(int rowId)
	{
	}

	internal static ModuleReferenceHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(ModuleReferenceHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(ModuleReferenceHandle handle)
	{
		return default;
	}

	public static explicit operator ModuleReferenceHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator ModuleReferenceHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(ModuleReferenceHandle left, ModuleReferenceHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ModuleReferenceHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(ModuleReferenceHandle left, ModuleReferenceHandle right)
	{
		return false;
	}
}
