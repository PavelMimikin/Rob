namespace System.Reflection.Metadata.Ecma335;

internal static class MetadataTokens
{
	public static readonly int TableCount;

	public static readonly int HeapCount;

	public static int GetRowNumber(this MetadataReader reader, EntityHandle handle)
	{
		return 0;
	}

	public static int GetHeapOffset(this MetadataReader reader, Handle handle)
	{
		return 0;
	}

	public static int GetToken(this MetadataReader reader, EntityHandle handle)
	{
		return 0;
	}

	public static int GetToken(this MetadataReader reader, Handle handle)
	{
		return 0;
	}

	private static int MapVirtualHandleRowId(MetadataReader reader, Handle handle)
	{
		return 0;
	}

	public static int GetRowNumber(EntityHandle handle)
	{
		return 0;
	}

	public static int GetHeapOffset(Handle handle)
	{
		return 0;
	}

	public static int GetHeapOffset(BlobHandle handle)
	{
		return 0;
	}

	public static int GetHeapOffset(GuidHandle handle)
	{
		return 0;
	}

	public static int GetHeapOffset(UserStringHandle handle)
	{
		return 0;
	}

	public static int GetHeapOffset(StringHandle handle)
	{
		return 0;
	}

	public static int GetToken(Handle handle)
	{
		return 0;
	}

	public static int GetToken(EntityHandle handle)
	{
		return 0;
	}

	public static bool TryGetTableIndex(HandleKind type, out TableIndex index)
	{
		index = default;
		return false;
	}

	public static bool TryGetHeapIndex(HandleKind type, out HeapIndex index)
	{
		index = default;
		return false;
	}

	public static Handle Handle(int token)
	{
		return default;
	}

	public static EntityHandle EntityHandle(int token)
	{
		return default;
	}

	public static EntityHandle EntityHandle(TableIndex tableIndex, int rowNumber)
	{
		return default;
	}

	public static EntityHandle Handle(TableIndex tableIndex, int rowNumber)
	{
		return default;
	}

	private static int ToRowId(int rowNumber)
	{
		return 0;
	}

	public static MethodDefinitionHandle MethodDefinitionHandle(int rowNumber)
	{
		return default;
	}

	public static MethodImplementationHandle MethodImplementationHandle(int rowNumber)
	{
		return default;
	}

	public static MethodSpecificationHandle MethodSpecificationHandle(int rowNumber)
	{
		return default;
	}

	public static TypeDefinitionHandle TypeDefinitionHandle(int rowNumber)
	{
		return default;
	}

	public static ExportedTypeHandle ExportedTypeHandle(int rowNumber)
	{
		return default;
	}

	public static TypeReferenceHandle TypeReferenceHandle(int rowNumber)
	{
		return default;
	}

	public static TypeSpecificationHandle TypeSpecificationHandle(int rowNumber)
	{
		return default;
	}

	public static InterfaceImplementationHandle InterfaceImplementationHandle(int rowNumber)
	{
		return default;
	}

	public static MemberReferenceHandle MemberReferenceHandle(int rowNumber)
	{
		return default;
	}

	public static FieldDefinitionHandle FieldDefinitionHandle(int rowNumber)
	{
		return default;
	}

	public static EventDefinitionHandle EventDefinitionHandle(int rowNumber)
	{
		return default;
	}

	public static PropertyDefinitionHandle PropertyDefinitionHandle(int rowNumber)
	{
		return default;
	}

	public static StandaloneSignatureHandle StandaloneSignatureHandle(int rowNumber)
	{
		return default;
	}

	public static ParameterHandle ParameterHandle(int rowNumber)
	{
		return default;
	}

	public static GenericParameterHandle GenericParameterHandle(int rowNumber)
	{
		return default;
	}

	public static GenericParameterConstraintHandle GenericParameterConstraintHandle(int rowNumber)
	{
		return default;
	}

	public static ModuleReferenceHandle ModuleReferenceHandle(int rowNumber)
	{
		return default;
	}

	public static AssemblyReferenceHandle AssemblyReferenceHandle(int rowNumber)
	{
		return default;
	}

	public static CustomAttributeHandle CustomAttributeHandle(int rowNumber)
	{
		return default;
	}

	public static DeclarativeSecurityAttributeHandle DeclarativeSecurityAttributeHandle(int rowNumber)
	{
		return default;
	}

	public static ConstantHandle ConstantHandle(int rowNumber)
	{
		return default;
	}

	public static ManifestResourceHandle ManifestResourceHandle(int rowNumber)
	{
		return default;
	}

	public static AssemblyFileHandle AssemblyFileHandle(int rowNumber)
	{
		return default;
	}

	public static DocumentHandle DocumentHandle(int rowNumber)
	{
		return default;
	}

	public static MethodDebugInformationHandle MethodDebugInformationHandle(int rowNumber)
	{
		return default;
	}

	public static LocalScopeHandle LocalScopeHandle(int rowNumber)
	{
		return default;
	}

	public static LocalVariableHandle LocalVariableHandle(int rowNumber)
	{
		return default;
	}

	public static LocalConstantHandle LocalConstantHandle(int rowNumber)
	{
		return default;
	}

	public static ImportScopeHandle ImportScopeHandle(int rowNumber)
	{
		return default;
	}

	public static CustomDebugInformationHandle CustomDebugInformationHandle(int rowNumber)
	{
		return default;
	}

	public static UserStringHandle UserStringHandle(int offset)
	{
		return default;
	}

	public static StringHandle StringHandle(int offset)
	{
		return default;
	}

	public static BlobHandle BlobHandle(int offset)
	{
		return default;
	}

	public static GuidHandle GuidHandle(int offset)
	{
		return default;
	}

	public static DocumentNameBlobHandle DocumentNameBlobHandle(int offset)
	{
		return default;
	}
}
