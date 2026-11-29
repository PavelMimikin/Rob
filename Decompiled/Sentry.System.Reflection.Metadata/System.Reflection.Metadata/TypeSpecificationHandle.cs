namespace System.Reflection.Metadata;

internal readonly struct TypeSpecificationHandle : IEquatable<TypeSpecificationHandle>
{
	private const uint tokenType = 452984832u;

	private const byte tokenTypeSmall = 27;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private TypeSpecificationHandle(int rowId)
	{
	}

	internal static TypeSpecificationHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(TypeSpecificationHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(TypeSpecificationHandle handle)
	{
		return default;
	}

	public static explicit operator TypeSpecificationHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator TypeSpecificationHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(TypeSpecificationHandle left, TypeSpecificationHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(TypeSpecificationHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(TypeSpecificationHandle left, TypeSpecificationHandle right)
	{
		return false;
	}
}
