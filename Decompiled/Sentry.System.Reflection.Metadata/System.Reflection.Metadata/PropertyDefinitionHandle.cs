namespace System.Reflection.Metadata;

internal readonly struct PropertyDefinitionHandle : IEquatable<PropertyDefinitionHandle>
{
	private const uint tokenType = 385875968u;

	private const byte tokenTypeSmall = 23;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private PropertyDefinitionHandle(int rowId)
	{
	}

	internal static PropertyDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(PropertyDefinitionHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(PropertyDefinitionHandle handle)
	{
		return default;
	}

	public static explicit operator PropertyDefinitionHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator PropertyDefinitionHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(PropertyDefinitionHandle left, PropertyDefinitionHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(PropertyDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(PropertyDefinitionHandle left, PropertyDefinitionHandle right)
	{
		return false;
	}
}
