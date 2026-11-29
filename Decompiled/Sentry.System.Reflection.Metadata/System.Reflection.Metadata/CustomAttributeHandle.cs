namespace System.Reflection.Metadata;

internal readonly struct CustomAttributeHandle : IEquatable<CustomAttributeHandle>
{
	private const uint tokenType = 201326592u;

	private const byte tokenTypeSmall = 12;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private CustomAttributeHandle(int rowId)
	{
	}

	internal static CustomAttributeHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(CustomAttributeHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(CustomAttributeHandle handle)
	{
		return default;
	}

	public static explicit operator CustomAttributeHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator CustomAttributeHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(CustomAttributeHandle left, CustomAttributeHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(CustomAttributeHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(CustomAttributeHandle left, CustomAttributeHandle right)
	{
		return false;
	}
}
