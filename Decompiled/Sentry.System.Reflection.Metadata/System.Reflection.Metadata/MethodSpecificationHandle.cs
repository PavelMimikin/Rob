namespace System.Reflection.Metadata;

internal readonly struct MethodSpecificationHandle : IEquatable<MethodSpecificationHandle>
{
	private const uint tokenType = 721420288u;

	private const byte tokenTypeSmall = 43;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private MethodSpecificationHandle(int rowId)
	{
	}

	internal static MethodSpecificationHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(MethodSpecificationHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(MethodSpecificationHandle handle)
	{
		return default;
	}

	public static explicit operator MethodSpecificationHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator MethodSpecificationHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(MethodSpecificationHandle left, MethodSpecificationHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(MethodSpecificationHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(MethodSpecificationHandle left, MethodSpecificationHandle right)
	{
		return false;
	}
}
