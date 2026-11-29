namespace System.Reflection.Metadata;

internal readonly struct MethodDefinitionHandle : IEquatable<MethodDefinitionHandle>
{
	private const uint tokenType = 100663296u;

	private const byte tokenTypeSmall = 6;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private MethodDefinitionHandle(int rowId)
	{
	}

	internal static MethodDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(MethodDefinitionHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(MethodDefinitionHandle handle)
	{
		return default;
	}

	public static explicit operator MethodDefinitionHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator MethodDefinitionHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(MethodDefinitionHandle left, MethodDefinitionHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(MethodDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(MethodDefinitionHandle left, MethodDefinitionHandle right)
	{
		return false;
	}

	public MethodDebugInformationHandle ToDebugInformationHandle()
	{
		return default;
	}
}
