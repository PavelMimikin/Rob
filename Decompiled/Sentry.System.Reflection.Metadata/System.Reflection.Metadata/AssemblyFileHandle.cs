namespace System.Reflection.Metadata;

internal readonly struct AssemblyFileHandle : IEquatable<AssemblyFileHandle>
{
	private const uint tokenType = 637534208u;

	private const byte tokenTypeSmall = 38;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private AssemblyFileHandle(int rowId)
	{
	}

	internal static AssemblyFileHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(AssemblyFileHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(AssemblyFileHandle handle)
	{
		return default;
	}

	public static explicit operator AssemblyFileHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator AssemblyFileHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(AssemblyFileHandle left, AssemblyFileHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(AssemblyFileHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(AssemblyFileHandle left, AssemblyFileHandle right)
	{
		return false;
	}
}
