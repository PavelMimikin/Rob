namespace System.Reflection.Metadata.Ecma335;

internal readonly struct EditAndContinueLogEntry : IEquatable<EditAndContinueLogEntry>
{
	public EntityHandle Handle { get; } = default;

	public EditAndContinueOperation Operation { get; } = EditAndContinueOperation.Default;

	public EditAndContinueLogEntry(EntityHandle handle, EditAndContinueOperation operation)
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(EditAndContinueLogEntry other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
