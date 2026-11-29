namespace System.Reflection.Metadata;

internal readonly struct LocalScopeHandle : IEquatable<LocalScopeHandle>
{
	private const uint tokenType = 838860800u;

	private const byte tokenTypeSmall = 50;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private LocalScopeHandle(int rowId)
	{
	}

	internal static LocalScopeHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(LocalScopeHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(LocalScopeHandle handle)
	{
		return default;
	}

	public static explicit operator LocalScopeHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator LocalScopeHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(LocalScopeHandle left, LocalScopeHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(LocalScopeHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(LocalScopeHandle left, LocalScopeHandle right)
	{
		return false;
	}
}
