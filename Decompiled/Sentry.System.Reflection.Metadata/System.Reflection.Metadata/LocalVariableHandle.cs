namespace System.Reflection.Metadata;

internal readonly struct LocalVariableHandle : IEquatable<LocalVariableHandle>
{
	private const uint tokenType = 855638016u;

	private const byte tokenTypeSmall = 51;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private LocalVariableHandle(int rowId)
	{
	}

	internal static LocalVariableHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(LocalVariableHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(LocalVariableHandle handle)
	{
		return default;
	}

	public static explicit operator LocalVariableHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator LocalVariableHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(LocalVariableHandle left, LocalVariableHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(LocalVariableHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(LocalVariableHandle left, LocalVariableHandle right)
	{
		return false;
	}
}
