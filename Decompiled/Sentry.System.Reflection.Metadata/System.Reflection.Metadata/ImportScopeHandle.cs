namespace System.Reflection.Metadata;

internal readonly struct ImportScopeHandle : IEquatable<ImportScopeHandle>
{
	private const uint tokenType = 889192448u;

	private const byte tokenTypeSmall = 53;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private ImportScopeHandle(int rowId)
	{
	}

	internal static ImportScopeHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(ImportScopeHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(ImportScopeHandle handle)
	{
		return default;
	}

	public static explicit operator ImportScopeHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator ImportScopeHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(ImportScopeHandle left, ImportScopeHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ImportScopeHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(ImportScopeHandle left, ImportScopeHandle right)
	{
		return false;
	}
}
