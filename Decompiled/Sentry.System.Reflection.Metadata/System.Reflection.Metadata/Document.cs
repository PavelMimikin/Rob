namespace System.Reflection.Metadata;

internal readonly struct Document
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private DocumentHandle Handle => default;

	public DocumentNameBlobHandle Name => default;

	public GuidHandle Language => default;

	public GuidHandle HashAlgorithm => default;

	public BlobHandle Hash => default;

	internal Document(MetadataReader reader, DocumentHandle handle)
	{
	}
}
