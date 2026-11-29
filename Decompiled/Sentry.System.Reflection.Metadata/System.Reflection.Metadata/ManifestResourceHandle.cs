namespace System.Reflection.Metadata;

internal readonly struct ManifestResourceHandle : IEquatable<ManifestResourceHandle>
{
	private const uint tokenType = 671088640u;

	private const byte tokenTypeSmall = 40;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private ManifestResourceHandle(int rowId)
	{
	}

	internal static ManifestResourceHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(ManifestResourceHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(ManifestResourceHandle handle)
	{
		return default;
	}

	public static explicit operator ManifestResourceHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator ManifestResourceHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(ManifestResourceHandle left, ManifestResourceHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(ManifestResourceHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(ManifestResourceHandle left, ManifestResourceHandle right)
	{
		return false;
	}
}
