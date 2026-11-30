using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Reflection.Internal;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection.Metadata
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class MetadataReader
	{
		[IsReadOnly]
		private struct ProjectionInfo
		{
			public readonly string WinRTNamespace;

			public readonly StringHandle.VirtualIndex ClrNamespace;

			public readonly StringHandle.VirtualIndex ClrName;

			public readonly AssemblyReferenceHandle.VirtualIndex AssemblyRef;

			public readonly TypeDefTreatment Treatment;

			public readonly TypeRefSignatureTreatment SignatureTreatment;

			public readonly bool IsIDisposable;

			public ProjectionInfo(string winRtNamespace, StringHandle.VirtualIndex clrNamespace, StringHandle.VirtualIndex clrName, AssemblyReferenceHandle.VirtualIndex clrAssembly, TypeDefTreatment treatment = TypeDefTreatment.RedirectedToClrType, TypeRefSignatureTreatment signatureTreatment = TypeRefSignatureTreatment.None, bool isIDisposable = false)
			{
				WinRTNamespace = null;
				ClrNamespace = StringHandle.VirtualIndex.System_Runtime_WindowsRuntime;
				ClrName = StringHandle.VirtualIndex.System_Runtime_WindowsRuntime;
				AssemblyRef = AssemblyReferenceHandle.VirtualIndex.System_Runtime;
				Treatment = TypeDefTreatment.None;
				SignatureTreatment = TypeRefSignatureTreatment.None;
				IsIDisposable = false;
			}
		}

		internal readonly NamespaceCache NamespaceCache;

		internal readonly System.Reflection.Internal.MemoryBlock Block;

		internal readonly int WinMDMscorlibRef;

		private readonly object _memoryOwnerObj;

		private readonly System.Reflection.Metadata.MetadataReaderOptions _options;

		private Dictionary<TypeDefinitionHandle, System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle>> _lazyNestedTypesMap;

		private readonly string _versionString;

		private readonly System.Reflection.Metadata.MetadataKind _metadataKind;

		private readonly System.Reflection.Metadata.Ecma335.MetadataStreamKind _metadataStreamKind;

		private readonly System.Reflection.Metadata.DebugMetadataHeader _debugMetadataHeader;

		internal StringHeap StringHeap;

		internal System.Reflection.Metadata.Ecma335.BlobHeap BlobHeap;

		internal GuidHeap GuidHeap;

		internal UserStringHeap UserStringHeap;

		internal bool IsMinimalDelta;

		private readonly System.Reflection.Metadata.Ecma335.TableMask _sortedTables;

		internal int[] TableRowCounts;

		internal ModuleTableReader ModuleTable;

		internal TypeRefTableReader TypeRefTable;

		internal TypeDefTableReader TypeDefTable;

		internal FieldPtrTableReader FieldPtrTable;

		internal FieldTableReader FieldTable;

		internal MethodPtrTableReader MethodPtrTable;

		internal MethodTableReader MethodDefTable;

		internal ParamPtrTableReader ParamPtrTable;

		internal ParamTableReader ParamTable;

		internal InterfaceImplTableReader InterfaceImplTable;

		internal MemberRefTableReader MemberRefTable;

		internal ConstantTableReader ConstantTable;

		internal CustomAttributeTableReader CustomAttributeTable;

		internal FieldMarshalTableReader FieldMarshalTable;

		internal DeclSecurityTableReader DeclSecurityTable;

		internal ClassLayoutTableReader ClassLayoutTable;

		internal FieldLayoutTableReader FieldLayoutTable;

		internal StandAloneSigTableReader StandAloneSigTable;

		internal EventMapTableReader EventMapTable;

		internal EventPtrTableReader EventPtrTable;

		internal EventTableReader EventTable;

		internal PropertyMapTableReader PropertyMapTable;

		internal PropertyPtrTableReader PropertyPtrTable;

		internal PropertyTableReader PropertyTable;

		internal MethodSemanticsTableReader MethodSemanticsTable;

		internal MethodImplTableReader MethodImplTable;

		internal ModuleRefTableReader ModuleRefTable;

		internal TypeSpecTableReader TypeSpecTable;

		internal ImplMapTableReader ImplMapTable;

		internal FieldRVATableReader FieldRvaTable;

		internal EnCLogTableReader EncLogTable;

		internal EnCMapTableReader EncMapTable;

		internal AssemblyTableReader AssemblyTable;

		internal AssemblyProcessorTableReader AssemblyProcessorTable;

		internal AssemblyOSTableReader AssemblyOSTable;

		internal AssemblyRefTableReader AssemblyRefTable;

		internal AssemblyRefProcessorTableReader AssemblyRefProcessorTable;

		internal AssemblyRefOSTableReader AssemblyRefOSTable;

		internal FileTableReader FileTable;

		internal ExportedTypeTableReader ExportedTypeTable;

		internal ManifestResourceTableReader ManifestResourceTable;

		internal NestedClassTableReader NestedClassTable;

		internal GenericParamTableReader GenericParamTable;

		internal MethodSpecTableReader MethodSpecTable;

		internal GenericParamConstraintTableReader GenericParamConstraintTable;

		internal System.Reflection.Metadata.Ecma335.DocumentTableReader DocumentTable;

		internal System.Reflection.Metadata.Ecma335.MethodDebugInformationTableReader MethodDebugInformationTable;

		internal LocalScopeTableReader LocalScopeTable;

		internal LocalVariableTableReader LocalVariableTable;

		internal LocalConstantTableReader LocalConstantTable;

		internal ImportScopeTableReader ImportScopeTable;

		internal StateMachineMethodTableReader StateMachineMethodTable;

		internal CustomDebugInformationTableReader CustomDebugInformationTable;

		private const int SmallIndexSize = 2;

		private const int LargeIndexSize = 4;

		[CompilerGenerated]
		private readonly MetadataStringDecoder _003CUTF8Decoder_003Ek__BackingField;

		internal const string ClrPrefix = "<CLR>";

		internal static readonly byte[] WinRTPrefix;

		private static string[] s_projectedTypeNames;

		private static ProjectionInfo[] s_projectionInfos;

		internal bool UseFieldPtrTable
		{
			get
			{
				return false;
			}
		}

		internal bool UseMethodPtrTable
		{
			get
			{
				return false;
			}
		}

		internal bool UseParamPtrTable
		{
			get
			{
				return false;
			}
		}

		internal bool UseEventPtrTable
		{
			get
			{
				return false;
			}
		}

		internal bool UsePropertyPtrTable
		{
			get
			{
				return false;
			}
		}

		[Nullable(0)]
		public unsafe byte* MetadataPointer
		{
			[NullableContext(0)]
			get
			{
				return null;
			}
		}

		public int MetadataLength
		{
			get
			{
				return 0;
			}
		}

		public System.Reflection.Metadata.MetadataReaderOptions Options
		{
			get
			{
				return System.Reflection.Metadata.MetadataReaderOptions.None;
			}
		}

		public string MetadataVersion
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		public System.Reflection.Metadata.DebugMetadataHeader DebugMetadataHeader
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		public System.Reflection.Metadata.MetadataKind MetadataKind
		{
			get
			{
				return System.Reflection.Metadata.MetadataKind.Ecma335;
			}
		}

		public MetadataStringComparer StringComparer
		{
			get
			{
				return default(MetadataStringComparer);
			}
		}

		public MetadataStringDecoder UTF8Decoder
		{
			[CompilerGenerated]
			get
			{
				return _003CUTF8Decoder_003Ek__BackingField;
			}
		}

		public bool IsAssembly
		{
			get
			{
				return false;
			}
		}

		public AssemblyReferenceHandleCollection AssemblyReferences
		{
			get
			{
				return default(AssemblyReferenceHandleCollection);
			}
		}

		public TypeDefinitionHandleCollection TypeDefinitions
		{
			get
			{
				return default(TypeDefinitionHandleCollection);
			}
		}

		public TypeReferenceHandleCollection TypeReferences
		{
			get
			{
				return default(TypeReferenceHandleCollection);
			}
		}

		public CustomAttributeHandleCollection CustomAttributes
		{
			get
			{
				return default(CustomAttributeHandleCollection);
			}
		}

		public DeclarativeSecurityAttributeHandleCollection DeclarativeSecurityAttributes
		{
			get
			{
				return default(DeclarativeSecurityAttributeHandleCollection);
			}
		}

		public MemberReferenceHandleCollection MemberReferences
		{
			get
			{
				return default(MemberReferenceHandleCollection);
			}
		}

		public ManifestResourceHandleCollection ManifestResources
		{
			get
			{
				return default(ManifestResourceHandleCollection);
			}
		}

		public AssemblyFileHandleCollection AssemblyFiles
		{
			get
			{
				return default(AssemblyFileHandleCollection);
			}
		}

		public ExportedTypeHandleCollection ExportedTypes
		{
			get
			{
				return default(ExportedTypeHandleCollection);
			}
		}

		public MethodDefinitionHandleCollection MethodDefinitions
		{
			get
			{
				return default(MethodDefinitionHandleCollection);
			}
		}

		public FieldDefinitionHandleCollection FieldDefinitions
		{
			get
			{
				return default(FieldDefinitionHandleCollection);
			}
		}

		public EventDefinitionHandleCollection EventDefinitions
		{
			get
			{
				return default(EventDefinitionHandleCollection);
			}
		}

		public PropertyDefinitionHandleCollection PropertyDefinitions
		{
			get
			{
				return default(PropertyDefinitionHandleCollection);
			}
		}

		public DocumentHandleCollection Documents
		{
			get
			{
				return default(DocumentHandleCollection);
			}
		}

		public MethodDebugInformationHandleCollection MethodDebugInformation
		{
			get
			{
				return default(MethodDebugInformationHandleCollection);
			}
		}

		public LocalScopeHandleCollection LocalScopes
		{
			get
			{
				return default(LocalScopeHandleCollection);
			}
		}

		public LocalVariableHandleCollection LocalVariables
		{
			get
			{
				return default(LocalVariableHandleCollection);
			}
		}

		public LocalConstantHandleCollection LocalConstants
		{
			get
			{
				return default(LocalConstantHandleCollection);
			}
		}

		public ImportScopeCollection ImportScopes
		{
			get
			{
				return default(ImportScopeCollection);
			}
		}

		public CustomDebugInformationHandleCollection CustomDebugInformation
		{
			get
			{
				return default(CustomDebugInformationHandleCollection);
			}
		}

		internal AssemblyName GetAssemblyName(StringHandle nameHandle, Version version, StringHandle cultureHandle, System.Reflection.Metadata.BlobHandle publicKeyOrTokenHandle, AssemblyHashAlgorithm assemblyHashAlgorithm, AssemblyFlags flags)
		{
			return null;
		}

		private AssemblyNameFlags GetAssemblyNameFlags(AssemblyFlags flags)
		{
			return AssemblyNameFlags.None;
		}

		private AssemblyContentType GetContentTypeFromAssemblyFlags(AssemblyFlags flags)
		{
			return AssemblyContentType.Default;
		}

		[NullableContext(0)]
		public unsafe MetadataReader(byte* metadata, int length)
		{
		}

		[NullableContext(0)]
		public unsafe MetadataReader(byte* metadata, int length, System.Reflection.Metadata.MetadataReaderOptions options)
		{
		}

		[NullableContext(0)]
		public unsafe MetadataReader(byte* metadata, int length, System.Reflection.Metadata.MetadataReaderOptions options, [Nullable(2)] MetadataStringDecoder utf8Decoder)
		{
		}

		[NullableContext(2)]
		internal unsafe MetadataReader([Nullable(0)] byte* metadata, int length, System.Reflection.Metadata.MetadataReaderOptions options, MetadataStringDecoder utf8Decoder, object memoryOwner)
		{
		}

		private void ReadMetadataHeader(ref System.Reflection.Metadata.BlobReader memReader, out string versionString)
		{
			versionString = null;
		}

		private System.Reflection.Metadata.MetadataKind GetMetadataKind(string versionString)
		{
			return System.Reflection.Metadata.MetadataKind.Ecma335;
		}

		private System.Reflection.Metadata.Ecma335.StreamHeader[] ReadStreamHeaders(ref System.Reflection.Metadata.BlobReader memReader)
		{
			return null;
		}

		private void InitializeStreamReaders([In][IsReadOnly] ref System.Reflection.Internal.MemoryBlock metadataRoot, System.Reflection.Metadata.Ecma335.StreamHeader[] streamHeaders, out System.Reflection.Metadata.Ecma335.MetadataStreamKind metadataStreamKind, out System.Reflection.Internal.MemoryBlock metadataTableStream, out System.Reflection.Internal.MemoryBlock standalonePdbStream)
		{
			metadataStreamKind = default(System.Reflection.Metadata.Ecma335.MetadataStreamKind);
			metadataTableStream = default(System.Reflection.Internal.MemoryBlock);
			standalonePdbStream = default(System.Reflection.Internal.MemoryBlock);
		}

		private void ReadMetadataTableHeader(ref System.Reflection.Metadata.BlobReader reader, out System.Reflection.Metadata.Ecma335.HeapSizes heapSizes, out int[] metadataTableRowCounts, out System.Reflection.Metadata.Ecma335.TableMask sortedTables)
		{
			heapSizes = default(System.Reflection.Metadata.Ecma335.HeapSizes);
			metadataTableRowCounts = null;
			sortedTables = default(System.Reflection.Metadata.Ecma335.TableMask);
		}

		private static int[] ReadMetadataTableRowCounts(ref System.Reflection.Metadata.BlobReader memReader, ulong presentTableMask)
		{
			return null;
		}

		internal static void ReadStandalonePortablePdbStream(System.Reflection.Internal.MemoryBlock pdbStreamBlock, int pdbStreamOffset, out System.Reflection.Metadata.DebugMetadataHeader debugMetadataHeader, out int[] externalTableRowCounts)
		{
			debugMetadataHeader = null;
			externalTableRowCounts = null;
		}

		private int GetReferenceSize(int[] rowCounts, System.Reflection.Metadata.Ecma335.TableIndex index)
		{
			return 0;
		}

		private void InitializeTableReaders(System.Reflection.Internal.MemoryBlock metadataTablesMemoryBlock, System.Reflection.Metadata.Ecma335.HeapSizes heapSizes, int[] rowCounts, int[] externalRowCountsOpt)
		{
		}

		private static int[] CombineRowCounts(int[] local, int[] external, System.Reflection.Metadata.Ecma335.TableIndex firstLocalTableIndex)
		{
			return null;
		}

		private int ComputeCodedTokenSize(int largeRowSize, int[] rowCounts, System.Reflection.Metadata.Ecma335.TableMask tablesReferenced)
		{
			return 0;
		}

		private bool IsDeclaredSorted(System.Reflection.Metadata.Ecma335.TableMask index)
		{
			return false;
		}

		internal void GetFieldRange(TypeDefinitionHandle typeDef, out int firstFieldRowId, out int lastFieldRowId)
		{
			firstFieldRowId = default(int);
			lastFieldRowId = default(int);
		}

		internal void GetMethodRange(TypeDefinitionHandle typeDef, out int firstMethodRowId, out int lastMethodRowId)
		{
			firstMethodRowId = default(int);
			lastMethodRowId = default(int);
		}

		internal void GetEventRange(TypeDefinitionHandle typeDef, out int firstEventRowId, out int lastEventRowId)
		{
			firstEventRowId = default(int);
			lastEventRowId = default(int);
		}

		internal void GetPropertyRange(TypeDefinitionHandle typeDef, out int firstPropertyRowId, out int lastPropertyRowId)
		{
			firstPropertyRowId = default(int);
			lastPropertyRowId = default(int);
		}

		internal void GetParameterRange(System.Reflection.Metadata.MethodDefinitionHandle methodDef, out int firstParamRowId, out int lastParamRowId)
		{
			firstParamRowId = default(int);
			lastParamRowId = default(int);
		}

		internal void GetLocalVariableRange(LocalScopeHandle scope, out int firstVariableRowId, out int lastVariableRowId)
		{
			firstVariableRowId = default(int);
			lastVariableRowId = default(int);
		}

		internal void GetLocalConstantRange(LocalScopeHandle scope, out int firstConstantRowId, out int lastConstantRowId)
		{
			firstConstantRowId = default(int);
			lastConstantRowId = default(int);
		}

		public AssemblyDefinition GetAssemblyDefinition()
		{
			return default(AssemblyDefinition);
		}

		public string GetString(StringHandle handle)
		{
			return null;
		}

		public string GetString(NamespaceDefinitionHandle handle)
		{
			return null;
		}

		public byte[] GetBlobBytes(System.Reflection.Metadata.BlobHandle handle)
		{
			return null;
		}

		[NullableContext(0)]
		public System.Collections.Immutable.ImmutableArray<byte> GetBlobContent(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Collections.Immutable.ImmutableArray<byte>);
		}

		public System.Reflection.Metadata.BlobReader GetBlobReader(System.Reflection.Metadata.BlobHandle handle)
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		public System.Reflection.Metadata.BlobReader GetBlobReader(StringHandle handle)
		{
			return default(System.Reflection.Metadata.BlobReader);
		}

		public string GetUserString(UserStringHandle handle)
		{
			return null;
		}

		public Guid GetGuid(GuidHandle handle)
		{
			return default(Guid);
		}

		public ModuleDefinition GetModuleDefinition()
		{
			return default(ModuleDefinition);
		}

		public AssemblyReference GetAssemblyReference(AssemblyReferenceHandle handle)
		{
			return default(AssemblyReference);
		}

		public TypeDefinition GetTypeDefinition(TypeDefinitionHandle handle)
		{
			return default(TypeDefinition);
		}

		public NamespaceDefinition GetNamespaceDefinitionRoot()
		{
			return default(NamespaceDefinition);
		}

		public NamespaceDefinition GetNamespaceDefinition(NamespaceDefinitionHandle handle)
		{
			return default(NamespaceDefinition);
		}

		private uint GetTypeDefTreatmentAndRowId(TypeDefinitionHandle handle)
		{
			return 0u;
		}

		public TypeReference GetTypeReference(TypeReferenceHandle handle)
		{
			return default(TypeReference);
		}

		private uint GetTypeRefTreatmentAndRowId(TypeReferenceHandle handle)
		{
			return 0u;
		}

		public ExportedType GetExportedType(ExportedTypeHandle handle)
		{
			return default(ExportedType);
		}

		public CustomAttributeHandleCollection GetCustomAttributes(EntityHandle handle)
		{
			return default(CustomAttributeHandleCollection);
		}

		public CustomAttribute GetCustomAttribute(CustomAttributeHandle handle)
		{
			return default(CustomAttribute);
		}

		private uint GetCustomAttributeTreatmentAndRowId(CustomAttributeHandle handle)
		{
			return 0u;
		}

		public DeclarativeSecurityAttribute GetDeclarativeSecurityAttribute(DeclarativeSecurityAttributeHandle handle)
		{
			return default(DeclarativeSecurityAttribute);
		}

		public Constant GetConstant(ConstantHandle handle)
		{
			return default(Constant);
		}

		public MethodDefinition GetMethodDefinition(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return default(MethodDefinition);
		}

		private uint GetMethodDefTreatmentAndRowId(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return 0u;
		}

		public FieldDefinition GetFieldDefinition(FieldDefinitionHandle handle)
		{
			return default(FieldDefinition);
		}

		private uint GetFieldDefTreatmentAndRowId(FieldDefinitionHandle handle)
		{
			return 0u;
		}

		public PropertyDefinition GetPropertyDefinition(PropertyDefinitionHandle handle)
		{
			return default(PropertyDefinition);
		}

		public EventDefinition GetEventDefinition(EventDefinitionHandle handle)
		{
			return default(EventDefinition);
		}

		public MethodImplementation GetMethodImplementation(MethodImplementationHandle handle)
		{
			return default(MethodImplementation);
		}

		public MemberReference GetMemberReference(MemberReferenceHandle handle)
		{
			return default(MemberReference);
		}

		private uint GetMemberRefTreatmentAndRowId(MemberReferenceHandle handle)
		{
			return 0u;
		}

		public MethodSpecification GetMethodSpecification(MethodSpecificationHandle handle)
		{
			return default(MethodSpecification);
		}

		public Parameter GetParameter(ParameterHandle handle)
		{
			return default(Parameter);
		}

		public GenericParameter GetGenericParameter(GenericParameterHandle handle)
		{
			return default(GenericParameter);
		}

		public GenericParameterConstraint GetGenericParameterConstraint(GenericParameterConstraintHandle handle)
		{
			return default(GenericParameterConstraint);
		}

		public ManifestResource GetManifestResource(ManifestResourceHandle handle)
		{
			return default(ManifestResource);
		}

		public AssemblyFile GetAssemblyFile(AssemblyFileHandle handle)
		{
			return default(AssemblyFile);
		}

		public StandaloneSignature GetStandaloneSignature(StandaloneSignatureHandle handle)
		{
			return default(StandaloneSignature);
		}

		public TypeSpecification GetTypeSpecification(TypeSpecificationHandle handle)
		{
			return default(TypeSpecification);
		}

		public ModuleReference GetModuleReference(ModuleReferenceHandle handle)
		{
			return default(ModuleReference);
		}

		public InterfaceImplementation GetInterfaceImplementation(InterfaceImplementationHandle handle)
		{
			return default(InterfaceImplementation);
		}

		internal TypeDefinitionHandle GetDeclaringType(System.Reflection.Metadata.MethodDefinitionHandle methodDef)
		{
			return default(TypeDefinitionHandle);
		}

		internal TypeDefinitionHandle GetDeclaringType(FieldDefinitionHandle fieldDef)
		{
			return default(TypeDefinitionHandle);
		}

		public string GetString(System.Reflection.Metadata.DocumentNameBlobHandle handle)
		{
			return null;
		}

		public System.Reflection.Metadata.Document GetDocument(System.Reflection.Metadata.DocumentHandle handle)
		{
			return default(System.Reflection.Metadata.Document);
		}

		public System.Reflection.Metadata.MethodDebugInformation GetMethodDebugInformation(System.Reflection.Metadata.MethodDebugInformationHandle handle)
		{
			return default(System.Reflection.Metadata.MethodDebugInformation);
		}

		public System.Reflection.Metadata.MethodDebugInformation GetMethodDebugInformation(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return default(System.Reflection.Metadata.MethodDebugInformation);
		}

		public LocalScope GetLocalScope(LocalScopeHandle handle)
		{
			return default(LocalScope);
		}

		public LocalVariable GetLocalVariable(LocalVariableHandle handle)
		{
			return default(LocalVariable);
		}

		public LocalConstant GetLocalConstant(LocalConstantHandle handle)
		{
			return default(LocalConstant);
		}

		public ImportScope GetImportScope(ImportScopeHandle handle)
		{
			return default(ImportScope);
		}

		public CustomDebugInformation GetCustomDebugInformation(CustomDebugInformationHandle handle)
		{
			return default(CustomDebugInformation);
		}

		public CustomDebugInformationHandleCollection GetCustomDebugInformation(EntityHandle handle)
		{
			return default(CustomDebugInformationHandleCollection);
		}

		public LocalScopeHandleCollection GetLocalScopes(System.Reflection.Metadata.MethodDefinitionHandle handle)
		{
			return default(LocalScopeHandleCollection);
		}

		public LocalScopeHandleCollection GetLocalScopes(System.Reflection.Metadata.MethodDebugInformationHandle handle)
		{
			return default(LocalScopeHandleCollection);
		}

		private void InitializeNestedTypesMap()
		{
		}

		[NullableContext(0)]
		internal System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle> GetNestedTypes(TypeDefinitionHandle typeDef)
		{
			return default(System.Collections.Immutable.ImmutableArray<TypeDefinitionHandle>);
		}

		private TypeDefTreatment GetWellKnownTypeDefinitionTreatment(TypeDefinitionHandle typeDef)
		{
			return TypeDefTreatment.None;
		}

		private int GetProjectionIndexForTypeReference(TypeReferenceHandle typeRef, out bool isIDisposable)
		{
			isIDisposable = default(bool);
			return 0;
		}

		internal static AssemblyReferenceHandle GetProjectedAssemblyRef(int projectionIndex)
		{
			return default(AssemblyReferenceHandle);
		}

		internal static StringHandle GetProjectedName(int projectionIndex)
		{
			return default(StringHandle);
		}

		internal static StringHandle GetProjectedNamespace(int projectionIndex)
		{
			return default(StringHandle);
		}

		internal static TypeRefSignatureTreatment GetProjectedSignatureTreatment(int projectionIndex)
		{
			return TypeRefSignatureTreatment.None;
		}

		private static void InitializeProjectedTypes()
		{
		}

		[Conditional("DEBUG")]
		private static void AssertSorted(string[] keys)
		{
		}

		internal static string[] GetProjectedTypeNames()
		{
			return null;
		}

		private static uint TreatmentAndRowId(byte treatment, int rowId)
		{
			return 0u;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal uint CalculateTypeDefTreatmentAndRowId(TypeDefinitionHandle handle)
		{
			return 0u;
		}

		private bool IsClrImplementationType(TypeDefinitionHandle typeDef)
		{
			return false;
		}

		internal uint CalculateTypeRefTreatmentAndRowId(TypeReferenceHandle handle)
		{
			return 0u;
		}

		private TypeRefTreatment GetSpecialTypeRefTreatment(TypeReferenceHandle handle)
		{
			return TypeRefTreatment.None;
		}

		private bool IsSystemAttribute(TypeReferenceHandle handle)
		{
			return false;
		}

		private bool NeedsWinRTPrefix(TypeAttributes flags, EntityHandle extends)
		{
			return false;
		}

		private uint CalculateMethodDefTreatmentAndRowId(System.Reflection.Metadata.MethodDefinitionHandle methodDef)
		{
			return 0u;
		}

		private MethodDefTreatment GetMethodTreatmentFromCustomAttributes(System.Reflection.Metadata.MethodDefinitionHandle methodDef)
		{
			return MethodDefTreatment.None;
		}

		private uint CalculateFieldDefTreatmentAndRowId(FieldDefinitionHandle handle)
		{
			return 0u;
		}

		private uint CalculateMemberRefTreatmentAndRowId(MemberReferenceHandle handle)
		{
			return 0u;
		}

		private bool ImplementsRedirectedInterface(MemberReferenceHandle memberRef, out bool isIDisposable)
		{
			isIDisposable = default(bool);
			return false;
		}

		private int FindMscorlibAssemblyRefNoProjection()
		{
			return 0;
		}

		internal CustomAttributeValueTreatment CalculateCustomAttributeValueTreatment(CustomAttributeHandle handle)
		{
			return CustomAttributeValueTreatment.None;
		}

		private bool IsWindowsAttributeUsageAttribute(EntityHandle targetType, CustomAttributeHandle attributeHandle)
		{
			return false;
		}

		private bool HasAttribute(EntityHandle token, string asciiNamespaceName, string asciiTypeName)
		{
			return false;
		}

		private bool GetAttributeTypeNameRaw(CustomAttributeHandle caHandle, out StringHandle namespaceName, out StringHandle typeName)
		{
			namespaceName = default(StringHandle);
			typeName = default(StringHandle);
			return false;
		}

		private EntityHandle GetAttributeTypeRaw(CustomAttributeHandle handle)
		{
			return default(EntityHandle);
		}
	}
}
