namespace System.Reflection.Metadata;

internal readonly struct AssemblyDefinition
{
	private readonly MetadataReader _reader = null;

	public AssemblyHashAlgorithm HashAlgorithm => AssemblyHashAlgorithm.None;

	public Version Version => null;

	public AssemblyFlags Flags => (AssemblyFlags)0;

	public StringHandle Name => default;

	public StringHandle Culture => default;

	public BlobHandle PublicKey => default;

	public AssemblyName GetAssemblyName()
	{
		return null;
	}

	internal AssemblyDefinition(MetadataReader reader)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	public DeclarativeSecurityAttributeHandleCollection GetDeclarativeSecurityAttributes()
	{
		return default;
	}
}
