namespace System.Reflection.Metadata;

internal readonly struct ConstantHandle : IEquatable<ConstantHandle>
{
	private const uint tokenType = 184549376u;

	private const byte tokenTypeSmall = 11;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private ConstantHandle(int rowId)
	{
	}

	internal static ConstantHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(ConstantHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(ConstantHandle handle)
	{
		return default;
	}

	public static explicit operator ConstantHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator ConstantHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(ConstantHandle left, ConstantHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ConstantHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(ConstantHandle left, ConstantHandle right)
	{
		return false;
	}
}
