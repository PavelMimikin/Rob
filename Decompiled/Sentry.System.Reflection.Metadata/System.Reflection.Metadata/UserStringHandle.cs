namespace System.Reflection.Metadata;

internal readonly struct UserStringHandle : IEquatable<UserStringHandle>
{
	private readonly int _offset = 0;

	public bool IsNil => false;

	private UserStringHandle(int offset)
	{
	}

	internal static UserStringHandle FromOffset(int heapOffset)
	{
		return default;
	}

	public static implicit operator Handle(UserStringHandle handle)
	{
		return default;
	}

	public static explicit operator UserStringHandle(Handle handle)
	{
		return default;
	}

	internal int GetHeapOffset()
	{
		return 0;
	}

	public static bool operator ==(UserStringHandle left, UserStringHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(UserStringHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(UserStringHandle left, UserStringHandle right)
	{
		return false;
	}
}
