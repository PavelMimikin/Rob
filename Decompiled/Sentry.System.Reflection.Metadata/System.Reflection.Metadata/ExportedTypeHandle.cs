namespace System.Reflection.Metadata;

internal readonly struct ExportedTypeHandle : IEquatable<ExportedTypeHandle>
{
	private const uint tokenType = 654311424u;

	private const byte tokenTypeSmall = 39;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private ExportedTypeHandle(int rowId)
	{
	}

	internal static ExportedTypeHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(ExportedTypeHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(ExportedTypeHandle handle)
	{
		return default;
	}

	public static explicit operator ExportedTypeHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator ExportedTypeHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(ExportedTypeHandle left, ExportedTypeHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ExportedTypeHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(ExportedTypeHandle left, ExportedTypeHandle right)
	{
		return false;
	}
}
