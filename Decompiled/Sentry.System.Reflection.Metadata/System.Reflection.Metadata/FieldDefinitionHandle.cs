namespace System.Reflection.Metadata;

internal readonly struct FieldDefinitionHandle : IEquatable<FieldDefinitionHandle>
{
	private const uint tokenType = 67108864u;

	private const byte tokenTypeSmall = 4;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private FieldDefinitionHandle(int rowId)
	{
	}

	internal static FieldDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(FieldDefinitionHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(FieldDefinitionHandle handle)
	{
		return default;
	}

	public static explicit operator FieldDefinitionHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator FieldDefinitionHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(FieldDefinitionHandle left, FieldDefinitionHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(FieldDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(FieldDefinitionHandle left, FieldDefinitionHandle right)
	{
		return false;
	}
}
