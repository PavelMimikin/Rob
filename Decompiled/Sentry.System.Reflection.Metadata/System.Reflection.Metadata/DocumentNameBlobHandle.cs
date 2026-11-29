namespace System.Reflection.Metadata;

internal readonly struct DocumentNameBlobHandle : IEquatable<DocumentNameBlobHandle>
{
	private readonly int _heapOffset = 0;

	public bool IsNil => false;

	private DocumentNameBlobHandle(int heapOffset)
	{
	}

	internal static DocumentNameBlobHandle FromOffset(int heapOffset)
	{
		return default;
	}

	public static implicit operator BlobHandle(DocumentNameBlobHandle handle)
	{
		return default;
	}

	public static explicit operator DocumentNameBlobHandle(BlobHandle handle)
	{
		return default;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(DocumentNameBlobHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(DocumentNameBlobHandle left, DocumentNameBlobHandle right)
	{
		return false;
	}

	public static bool operator !=(DocumentNameBlobHandle left, DocumentNameBlobHandle right)
	{
		return false;
	}
}
