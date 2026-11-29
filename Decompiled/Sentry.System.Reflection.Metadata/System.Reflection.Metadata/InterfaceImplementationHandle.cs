namespace System.Reflection.Metadata;

internal readonly struct InterfaceImplementationHandle : IEquatable<InterfaceImplementationHandle>
{
	private const uint tokenType = 150994944u;

	private const byte tokenTypeSmall = 9;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	internal InterfaceImplementationHandle(int rowId)
	{
	}

	internal static InterfaceImplementationHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(InterfaceImplementationHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(InterfaceImplementationHandle handle)
	{
		return default;
	}

	public static explicit operator InterfaceImplementationHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator InterfaceImplementationHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(InterfaceImplementationHandle left, InterfaceImplementationHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(InterfaceImplementationHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(InterfaceImplementationHandle left, InterfaceImplementationHandle right)
	{
		return false;
	}
}
