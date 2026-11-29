namespace System.Reflection.Metadata;

internal readonly struct MemberReferenceHandle : IEquatable<MemberReferenceHandle>
{
	private const uint tokenType = 167772160u;

	private const byte tokenTypeSmall = 10;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private MemberReferenceHandle(int rowId)
	{
	}

	internal static MemberReferenceHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(MemberReferenceHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(MemberReferenceHandle handle)
	{
		return default;
	}

	public static explicit operator MemberReferenceHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator MemberReferenceHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(MemberReferenceHandle left, MemberReferenceHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(MemberReferenceHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(MemberReferenceHandle left, MemberReferenceHandle right)
	{
		return false;
	}
}
