namespace System.Reflection.Metadata;

internal readonly struct LocalConstantHandle : IEquatable<LocalConstantHandle>
{
	private const uint tokenType = 872415232u;

	private const byte tokenTypeSmall = 52;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private LocalConstantHandle(int rowId)
	{
	}

	internal static LocalConstantHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(LocalConstantHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(LocalConstantHandle handle)
	{
		return default;
	}

	public static explicit operator LocalConstantHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator LocalConstantHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(LocalConstantHandle left, LocalConstantHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(LocalConstantHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(LocalConstantHandle left, LocalConstantHandle right)
	{
		return false;
	}
}
