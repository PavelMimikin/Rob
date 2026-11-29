namespace System.Reflection.Metadata;

internal readonly struct CustomDebugInformation
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private CustomDebugInformationHandle Handle => default;

	public EntityHandle Parent => default;

	public GuidHandle Kind => default;

	public BlobHandle Value => default;

	internal CustomDebugInformation(MetadataReader reader, CustomDebugInformationHandle handle)
	{
	}
}
