namespace System.Reflection.Metadata;

internal readonly struct CustomDebugInformationHandle : IEquatable<CustomDebugInformationHandle>
{
	private const uint tokenType = 922746880u;

	private const byte tokenTypeSmall = 55;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private CustomDebugInformationHandle(int rowId)
	{
	}

	internal static CustomDebugInformationHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(CustomDebugInformationHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(CustomDebugInformationHandle handle)
	{
		return default;
	}

	public static explicit operator CustomDebugInformationHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator CustomDebugInformationHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(CustomDebugInformationHandle left, CustomDebugInformationHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(CustomDebugInformationHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(CustomDebugInformationHandle left, CustomDebugInformationHandle right)
	{
		return false;
	}
}
