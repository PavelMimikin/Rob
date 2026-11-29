namespace System.Reflection.Metadata;

internal readonly struct DeclarativeSecurityAttribute
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	public DeclarativeSecurityAction Action => DeclarativeSecurityAction.None;

	public EntityHandle Parent => default;

	public BlobHandle PermissionSet => default;

	internal DeclarativeSecurityAttribute(MetadataReader reader, int rowId)
	{
	}
}
