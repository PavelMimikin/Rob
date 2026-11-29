namespace System.Reflection.Metadata;

internal readonly struct ImportScope
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private ImportScopeHandle Handle => default;

	public ImportScopeHandle Parent => default;

	public BlobHandle ImportsBlob => default;

	internal ImportScope(MetadataReader reader, ImportScopeHandle handle)
	{
	}

	public ImportDefinitionCollection GetImports()
	{
		return default;
	}
}
