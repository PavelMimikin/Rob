namespace System.Reflection.Metadata;

internal readonly struct DeclarativeSecurityAttributeHandle : IEquatable<DeclarativeSecurityAttributeHandle>
{
	private const uint tokenType = 234881024u;

	private const byte tokenTypeSmall = 14;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private DeclarativeSecurityAttributeHandle(int rowId)
	{
	}

	internal static DeclarativeSecurityAttributeHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(DeclarativeSecurityAttributeHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(DeclarativeSecurityAttributeHandle handle)
	{
		return default;
	}

	public static explicit operator DeclarativeSecurityAttributeHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator DeclarativeSecurityAttributeHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(DeclarativeSecurityAttributeHandle left, DeclarativeSecurityAttributeHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(DeclarativeSecurityAttributeHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(DeclarativeSecurityAttributeHandle left, DeclarativeSecurityAttributeHandle right)
	{
		return false;
	}
}
