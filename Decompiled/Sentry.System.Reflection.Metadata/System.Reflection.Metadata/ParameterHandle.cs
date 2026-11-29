namespace System.Reflection.Metadata;

internal readonly struct ParameterHandle : IEquatable<ParameterHandle>
{
	private const uint tokenType = 134217728u;

	private const byte tokenTypeSmall = 8;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private ParameterHandle(int rowId)
	{
	}

	internal static ParameterHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(ParameterHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(ParameterHandle handle)
	{
		return default;
	}

	public static explicit operator ParameterHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator ParameterHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(ParameterHandle left, ParameterHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ParameterHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(ParameterHandle left, ParameterHandle right)
	{
		return false;
	}
}
