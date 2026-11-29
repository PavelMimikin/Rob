namespace System.Reflection.Metadata;

internal readonly struct TypeReferenceHandle : IEquatable<TypeReferenceHandle>
{
	private const uint tokenType = 16777216u;

	private const byte tokenTypeSmall = 1;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private TypeReferenceHandle(int rowId)
	{
	}

	internal static TypeReferenceHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(TypeReferenceHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(TypeReferenceHandle handle)
	{
		return default;
	}

	public static explicit operator TypeReferenceHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator TypeReferenceHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(TypeReferenceHandle left, TypeReferenceHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(TypeReferenceHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(TypeReferenceHandle left, TypeReferenceHandle right)
	{
		return false;
	}
}
