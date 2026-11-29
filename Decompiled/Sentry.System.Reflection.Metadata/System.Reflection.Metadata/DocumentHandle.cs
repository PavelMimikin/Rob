namespace System.Reflection.Metadata;

internal readonly struct DocumentHandle : IEquatable<DocumentHandle>
{
	private const uint tokenType = 805306368u;

	private const byte tokenTypeSmall = 48;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private DocumentHandle(int rowId)
	{
	}

	internal static DocumentHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(DocumentHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(DocumentHandle handle)
	{
		return default;
	}

	public static explicit operator DocumentHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator DocumentHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(DocumentHandle left, DocumentHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(DocumentHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(DocumentHandle left, DocumentHandle right)
	{
		return false;
	}
}
