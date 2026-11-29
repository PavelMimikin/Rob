namespace System.Reflection.Metadata;

internal readonly struct EventDefinitionHandle : IEquatable<EventDefinitionHandle>
{
	private const uint tokenType = 335544320u;

	private const byte tokenTypeSmall = 20;

	private readonly int _rowId = 0;

	public bool IsNil => false;

	internal int RowId => 0;

	private EventDefinitionHandle(int rowId)
	{
	}

	internal static EventDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static implicit operator Handle(EventDefinitionHandle handle)
	{
		return default;
	}

	public static implicit operator EntityHandle(EventDefinitionHandle handle)
	{
		return default;
	}

	public static explicit operator EventDefinitionHandle(Handle handle)
	{
		return default;
	}

	public static explicit operator EventDefinitionHandle(EntityHandle handle)
	{
		return default;
	}

	public static bool operator ==(EventDefinitionHandle left, EventDefinitionHandle right)
	{
		return false;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(EventDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator !=(EventDefinitionHandle left, EventDefinitionHandle right)
	{
		return false;
	}
}
