namespace System.Reflection.Metadata;

internal readonly struct AssemblyReference
{
	private readonly MetadataReader _reader = null;

	private readonly uint _treatmentAndRowId = 0u;

	private static readonly Version s_version_4_0_0_0;

	private int RowId => 0;

	private bool IsVirtual => false;

	public Version Version => null;

	public AssemblyFlags Flags => (AssemblyFlags)0;

	public StringHandle Name => default;

	public StringHandle Culture => default;

	public BlobHandle PublicKeyOrToken => default;

	public BlobHandle HashValue => default;

	public AssemblyName GetAssemblyName()
	{
		return null;
	}

	internal AssemblyReference(MetadataReader reader, uint treatmentAndRowId)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	private Version GetVirtualVersion()
	{
		return null;
	}

	private AssemblyFlags GetVirtualFlags()
	{
		return (AssemblyFlags)0;
	}

	private StringHandle GetVirtualName()
	{
		return default;
	}

	private StringHandle.VirtualIndex GetVirtualNameIndex(AssemblyReferenceHandle.VirtualIndex index)
	{
		return StringHandle.VirtualIndex.System_Runtime_WindowsRuntime;
	}

	private StringHandle GetVirtualCulture()
	{
		return default;
	}

	private BlobHandle GetVirtualPublicKeyOrToken()
	{
		return default;
	}

	private BlobHandle GetVirtualHashValue()
	{
		return default;
	}

	private CustomAttributeHandleCollection GetVirtualCustomAttributes()
	{
		return default;
	}
}
