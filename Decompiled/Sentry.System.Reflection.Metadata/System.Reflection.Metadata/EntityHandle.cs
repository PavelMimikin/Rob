namespace System.Reflection.Metadata;

internal readonly struct EntityHandle : IEquatable<EntityHandle>
{
	private readonly uint _vToken = 0u;

	public static readonly ModuleDefinitionHandle ModuleDefinition;

	public static readonly AssemblyDefinitionHandle AssemblyDefinition;

	internal uint Type => 0u;

	internal uint VType => 0u;

	internal bool IsVirtual => false;

	public bool IsNil => false;

	internal int RowId => 0;

	internal uint SpecificHandleValue => 0u;

	public HandleKind Kind => HandleKind.ModuleDefinition;

	internal int Token => 0;

	internal EntityHandle(uint vToken)
	{
	}

	public static implicit operator Handle(EntityHandle handle)
	{
		return default;
	}

	public static explicit operator EntityHandle(Handle handle)
	{
		return default;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(EntityHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(EntityHandle left, EntityHandle right)
	{
		return false;
	}

	public static bool operator !=(EntityHandle left, EntityHandle right)
	{
		return false;
	}

	internal static int Compare(EntityHandle left, EntityHandle right)
	{
		return 0;
	}
}
