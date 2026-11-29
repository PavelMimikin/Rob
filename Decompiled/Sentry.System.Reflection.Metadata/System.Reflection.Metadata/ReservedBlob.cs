namespace System.Reflection.Metadata;

internal readonly struct ReservedBlob<THandle> where THandle : struct
{
	public THandle Handle { get; } = default;

	public Blob Content { get; } = default;

	internal ReservedBlob(THandle handle, Blob content)
	{
	}

	public BlobWriter CreateWriter()
	{
		return default;
	}
}
