namespace System.Reflection.Metadata;

internal readonly struct MethodDebugInformationHandle : IEquatable<MethodDebugInformationHandle>
{
	private const uint tokenType = 822083584u;

	private const byte tokenTypeSmall = 49;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private MethodDebugInformationHandle(int rowId)
	{
	}

	internal static MethodDebugInformationHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(MethodDebugInformationHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(MethodDebugInformationHandle handle)
	{
		return default;
	}

	public static explicit operator MethodDebugInformationHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator MethodDebugInformationHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(MethodDebugInformationHandle left, MethodDebugInformationHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(MethodDebugInformationHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(MethodDebugInformationHandle left, MethodDebugInformationHandle right)
	{
		return false;
	}

	public MethodDefinitionHandle ToDefinitionHandle()
	{
		return default;
	}
}
