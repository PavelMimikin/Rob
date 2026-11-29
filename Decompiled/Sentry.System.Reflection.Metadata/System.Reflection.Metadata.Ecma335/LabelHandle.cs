namespace System.Reflection.Metadata.Ecma335;

internal readonly struct LabelHandle : IEquatable<LabelHandle>
{
	public int Id { get; } = 0;

	public bool IsNil => false;

	internal LabelHandle(int id)
	{
	}

	public bool Equals(LabelHandle other)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(LabelHandle left, LabelHandle right)
	{
		return false;
	}

	public static bool operator !=(LabelHandle left, LabelHandle right)
	{
		return false;
	}
}
