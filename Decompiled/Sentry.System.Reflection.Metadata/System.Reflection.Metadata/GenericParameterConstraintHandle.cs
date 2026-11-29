namespace System.Reflection.Metadata;

internal readonly struct GenericParameterConstraintHandle : IEquatable<GenericParameterConstraintHandle>
{
	private const uint tokenType = 738197504u;

	private const byte tokenTypeSmall = 44;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private GenericParameterConstraintHandle(int rowId)
	{
	}

	internal static GenericParameterConstraintHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(GenericParameterConstraintHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(GenericParameterConstraintHandle handle)
	{
		return default;
	}

	public static explicit operator GenericParameterConstraintHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator GenericParameterConstraintHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(GenericParameterConstraintHandle left, GenericParameterConstraintHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(GenericParameterConstraintHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(GenericParameterConstraintHandle left, GenericParameterConstraintHandle right)
	{
		return false;
	}
}
