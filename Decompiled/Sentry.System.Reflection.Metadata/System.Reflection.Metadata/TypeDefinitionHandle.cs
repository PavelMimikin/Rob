namespace System.Reflection.Metadata;

internal readonly struct TypeDefinitionHandle : IEquatable<TypeDefinitionHandle>
{
	private const uint tokenType = 33554432u;

	private const byte tokenTypeSmall = 2;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private TypeDefinitionHandle(int rowId)
	{
	}

	internal static TypeDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(TypeDefinitionHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(TypeDefinitionHandle handle)
	{
		return default;
	}

	public static explicit operator TypeDefinitionHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator TypeDefinitionHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(TypeDefinitionHandle left, TypeDefinitionHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(TypeDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(TypeDefinitionHandle left, TypeDefinitionHandle right)
	{
		return false;
	}
}
