namespace System.Reflection.Metadata;

internal readonly struct GuidHandle : IEquatable<GuidHandle>
{
	private readonly int _index = 0;

	public bool IsNil => false;

	internal int Index => 0;

	private GuidHandle(int index)
	{
	}

	internal static GuidHandle FromIndex(int heapIndex)
	{
		return default;
	}

	public static implicit operator Handle(GuidHandle handle)
	{
		return default;
	}

	public static explicit operator GuidHandle(Handle handle)
	{
		return default;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(GuidHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(GuidHandle left, GuidHandle right)
	{
		return false;
	}

	public static bool operator !=(GuidHandle left, GuidHandle right)
	{
		return false;
	}
}
