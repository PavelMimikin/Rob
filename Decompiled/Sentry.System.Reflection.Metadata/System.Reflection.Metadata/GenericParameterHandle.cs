namespace System.Reflection.Metadata;

internal readonly struct GenericParameterHandle : IEquatable<GenericParameterHandle>
{
	private const uint tokenType = 704643072u;

	private const byte tokenTypeSmall = 42;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private GenericParameterHandle(int rowId)
	{
	}

	internal static GenericParameterHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(GenericParameterHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(GenericParameterHandle handle)
	{
		return default;
	}

	public static explicit operator GenericParameterHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator GenericParameterHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(GenericParameterHandle left, GenericParameterHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(GenericParameterHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(GenericParameterHandle left, GenericParameterHandle right)
	{
		return false;
	}
}
