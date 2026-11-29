namespace System.Reflection.Metadata;

internal readonly struct MethodImplementationHandle : IEquatable<MethodImplementationHandle>
{
	private const uint tokenType = 419430400u;

	private const byte tokenTypeSmall = 25;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private MethodImplementationHandle(int rowId)
	{
	}

	internal static MethodImplementationHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(MethodImplementationHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(MethodImplementationHandle handle)
	{
		return default;
	}

	public static explicit operator MethodImplementationHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator MethodImplementationHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(MethodImplementationHandle left, MethodImplementationHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(MethodImplementationHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(MethodImplementationHandle left, MethodImplementationHandle right)
	{
		return false;
	}
}
