namespace System.Reflection.Metadata;

internal readonly struct StandaloneSignatureHandle : IEquatable<StandaloneSignatureHandle>
{
	private const uint tokenType = 285212672u;

	private const byte tokenTypeSmall = 17;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private StandaloneSignatureHandle(int rowId)
	{
	}

	internal static StandaloneSignatureHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(StandaloneSignatureHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(StandaloneSignatureHandle handle)
	{
		return default;
	}

	public static explicit operator StandaloneSignatureHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator StandaloneSignatureHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(StandaloneSignatureHandle left, StandaloneSignatureHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(StandaloneSignatureHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(StandaloneSignatureHandle left, StandaloneSignatureHandle right)
	{
		return false;
	}
}
