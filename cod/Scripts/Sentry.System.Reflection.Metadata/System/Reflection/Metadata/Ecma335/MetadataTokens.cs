using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class MetadataTokens
	{
		public static readonly int TableCount;

		public static readonly int HeapCount;

		public static int GetRowNumber(this System.Reflection.Metadata.MetadataReader reader, EntityHandle handle)
		{
			return 0;
		}

		public static int GetHeapOffset(this System.Reflection.Metadata.MetadataReader reader, System.Reflection.Metadata.Handle handle)
		{
			return 0;
		}

		public static int GetToken(this System.Reflection.Metadata.MetadataReader reader, EntityHandle handle)
		{
			return 0;
		}

		public static int GetToken(this System.Reflection.Metadata.MetadataReader reader, System.Reflection.Metadata.Handle handle)
		{
			return 0;
		}

		private static int MapVirtualHandleRowId(System.Reflection.Metadata.MetadataReader reader, System.Reflection.Metadata.Handle handle)
		{
			return 0;
		}

		public static int GetRowNumber(EntityHandle handle)
		{
			return 0;
		}

		public static int GetHeapOffset(System.Reflection.Metadata.Handle handle)
		{
			return 0;
		}

		public static int GetHeapOffset(System.Reflection.Metadata.BlobHandle handle)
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

		public static int GetToken(System.Reflection.Metadata.Handle handle)
		{
			return 0;
		}

		public static int GetToken(EntityHandle handle)
		{
			return 0;
		}

		public static bool TryGetTableIndex(System.Reflection.Metadata.HandleKind type, out System.Reflection.Metadata.Ecma335.TableIndex index)
		{
			index = default(System.Reflection.Metadata.Ecma335.TableIndex);
			return false;
		}

		public static bool TryGetHeapIndex(System.Reflection.Metadata.HandleKind type, out HeapIndex index)
		{
			index = default(HeapIndex);
			return false;
		}

		public static System.Reflection.Metadata.Handle Handle(int token)
		{
			return default(System.Reflection.Metadata.Handle);
		}

		public static EntityHandle EntityHandle(int token)
		{
			return default(EntityHandle);
		}

		public static EntityHandle EntityHandle(System.Reflection.Metadata.Ecma335.TableIndex tableIndex, int rowNumber)
		{
			return default(EntityHandle);
		}

		public static EntityHandle Handle(System.Reflection.Metadata.Ecma335.TableIndex tableIndex, int rowNumber)
		{
			return default(EntityHandle);
		}

		private static int ToRowId(int rowNumber)
		{
			return 0;
		}

		public static System.Reflection.Metadata.MethodDefinitionHandle MethodDefinitionHandle(int rowNumber)
		{
			return default(System.Reflection.Metadata.MethodDefinitionHandle);
		}

		public static MethodImplementationHandle MethodImplementationHandle(int rowNumber)
		{
			return default(MethodImplementationHandle);
		}

		public static MethodSpecificationHandle MethodSpecificationHandle(int rowNumber)
		{
			return default(MethodSpecificationHandle);
		}

		public static TypeDefinitionHandle TypeDefinitionHandle(int rowNumber)
		{
			return default(TypeDefinitionHandle);
		}

		public static ExportedTypeHandle ExportedTypeHandle(int rowNumber)
		{
			return default(ExportedTypeHandle);
		}

		public static TypeReferenceHandle TypeReferenceHandle(int rowNumber)
		{
			return default(TypeReferenceHandle);
		}

		public static TypeSpecificationHandle TypeSpecificationHandle(int rowNumber)
		{
			return default(TypeSpecificationHandle);
		}

		public static InterfaceImplementationHandle InterfaceImplementationHandle(int rowNumber)
		{
			return default(InterfaceImplementationHandle);
		}

		public static MemberReferenceHandle MemberReferenceHandle(int rowNumber)
		{
			return default(MemberReferenceHandle);
		}

		public static FieldDefinitionHandle FieldDefinitionHandle(int rowNumber)
		{
			return default(FieldDefinitionHandle);
		}

		public static EventDefinitionHandle EventDefinitionHandle(int rowNumber)
		{
			return default(EventDefinitionHandle);
		}

		public static PropertyDefinitionHandle PropertyDefinitionHandle(int rowNumber)
		{
			return default(PropertyDefinitionHandle);
		}

		public static StandaloneSignatureHandle StandaloneSignatureHandle(int rowNumber)
		{
			return default(StandaloneSignatureHandle);
		}

		public static ParameterHandle ParameterHandle(int rowNumber)
		{
			return default(ParameterHandle);
		}

		public static GenericParameterHandle GenericParameterHandle(int rowNumber)
		{
			return default(GenericParameterHandle);
		}

		public static GenericParameterConstraintHandle GenericParameterConstraintHandle(int rowNumber)
		{
			return default(GenericParameterConstraintHandle);
		}

		public static ModuleReferenceHandle ModuleReferenceHandle(int rowNumber)
		{
			return default(ModuleReferenceHandle);
		}

		public static AssemblyReferenceHandle AssemblyReferenceHandle(int rowNumber)
		{
			return default(AssemblyReferenceHandle);
		}

		public static CustomAttributeHandle CustomAttributeHandle(int rowNumber)
		{
			return default(CustomAttributeHandle);
		}

		public static DeclarativeSecurityAttributeHandle DeclarativeSecurityAttributeHandle(int rowNumber)
		{
			return default(DeclarativeSecurityAttributeHandle);
		}

		public static ConstantHandle ConstantHandle(int rowNumber)
		{
			return default(ConstantHandle);
		}

		public static ManifestResourceHandle ManifestResourceHandle(int rowNumber)
		{
			return default(ManifestResourceHandle);
		}

		public static AssemblyFileHandle AssemblyFileHandle(int rowNumber)
		{
			return default(AssemblyFileHandle);
		}

		public static System.Reflection.Metadata.DocumentHandle DocumentHandle(int rowNumber)
		{
			return default(System.Reflection.Metadata.DocumentHandle);
		}

		public static System.Reflection.Metadata.MethodDebugInformationHandle MethodDebugInformationHandle(int rowNumber)
		{
			return default(System.Reflection.Metadata.MethodDebugInformationHandle);
		}

		public static LocalScopeHandle LocalScopeHandle(int rowNumber)
		{
			return default(LocalScopeHandle);
		}

		public static LocalVariableHandle LocalVariableHandle(int rowNumber)
		{
			return default(LocalVariableHandle);
		}

		public static LocalConstantHandle LocalConstantHandle(int rowNumber)
		{
			return default(LocalConstantHandle);
		}

		public static ImportScopeHandle ImportScopeHandle(int rowNumber)
		{
			return default(ImportScopeHandle);
		}

		public static CustomDebugInformationHandle CustomDebugInformationHandle(int rowNumber)
		{
			return default(CustomDebugInformationHandle);
		}

		public static UserStringHandle UserStringHandle(int offset)
		{
			return default(UserStringHandle);
		}

		public static StringHandle StringHandle(int offset)
		{
			return default(StringHandle);
		}

		public static System.Reflection.Metadata.BlobHandle BlobHandle(int offset)
		{
			return default(System.Reflection.Metadata.BlobHandle);
		}

		public static GuidHandle GuidHandle(int offset)
		{
			return default(GuidHandle);
		}

		public static System.Reflection.Metadata.DocumentNameBlobHandle DocumentNameBlobHandle(int offset)
		{
			return default(System.Reflection.Metadata.DocumentNameBlobHandle);
		}
	}
}
