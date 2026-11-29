using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Reflection.Internal;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata;

internal sealed class MetadataReader
{
	private readonly struct ProjectionInfo(string winRtNamespace, StringHandle.VirtualIndex clrNamespace, StringHandle.VirtualIndex clrName, AssemblyReferenceHandle.VirtualIndex clrAssembly, TypeDefTreatment treatment = TypeDefTreatment.RedirectedToClrType, TypeRefSignatureTreatment signatureTreatment = TypeRefSignatureTreatment.None, bool isIDisposable = false)
	{
		public readonly string WinRTNamespace = null;

		public readonly StringHandle.VirtualIndex ClrNamespace = StringHandle.VirtualIndex.System_Runtime_WindowsRuntime;

		public readonly StringHandle.VirtualIndex ClrName = StringHandle.VirtualIndex.System_Runtime_WindowsRuntime;

		public readonly AssemblyReferenceHandle.VirtualIndex AssemblyRef = AssemblyReferenceHandle.VirtualIndex.System_Runtime;

		public readonly TypeDefTreatment Treatment = TypeDefTreatment.None;

		public readonly TypeRefSignatureTreatment SignatureTreatment = TypeRefSignatureTreatment.None;

		public readonly bool IsIDisposable = false;
	}

	internal readonly NamespaceCache NamespaceCache;

	internal readonly MemoryBlock Block;

	internal readonly int WinMDMscorlibRef;

	private readonly object _memoryOwnerObj;

	private readonly MetadataReaderOptions _options;

	private Dictionary<TypeDefinitionHandle, ImmutableArray<TypeDefinitionHandle>> _lazyNestedTypesMap;

	private readonly string _versionString;

	private readonly MetadataKind _metadataKind;

	private readonly MetadataStreamKind _metadataStreamKind;

	private readonly DebugMetadataHeader _debugMetadataHeader;

	internal StringHeap StringHeap;

	internal BlobHeap BlobHeap;

	internal GuidHeap GuidHeap;

	internal UserStringHeap UserStringHeap;

	internal bool IsMinimalDelta;

	private readonly TableMask _sortedTables;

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

	internal DocumentTableReader DocumentTable;

	internal MethodDebugInformationTableReader MethodDebugInformationTable;

	internal LocalScopeTableReader LocalScopeTable;

	internal LocalVariableTableReader LocalVariableTable;

	internal LocalConstantTableReader LocalConstantTable;

	internal ImportScopeTableReader ImportScopeTable;

	internal StateMachineMethodTableReader StateMachineMethodTable;

	internal CustomDebugInformationTableReader CustomDebugInformationTable;

	private const int SmallIndexSize = 2;

	private const int LargeIndexSize = 4;

	internal const string ClrPrefix = "<CLR>";

	internal static readonly byte[] WinRTPrefix;

	private static string[] s_projectedTypeNames;

	private static ProjectionInfo[] s_projectionInfos;

	internal bool UseFieldPtrTable => false;

	internal bool UseMethodPtrTable => false;

	internal bool UseParamPtrTable => false;

	internal bool UseEventPtrTable => false;

	internal bool UsePropertyPtrTable => false;

	public unsafe byte* MetadataPointer => null;

	public int MetadataLength => 0;

	public MetadataReaderOptions Options => MetadataReaderOptions.None;

	public string MetadataVersion => null;

	public DebugMetadataHeader? DebugMetadataHeader => null;

	public MetadataKind MetadataKind => MetadataKind.Ecma335;

	public MetadataStringComparer StringComparer => default;

	public MetadataStringDecoder UTF8Decoder { get; }

	public bool IsAssembly => false;

	public AssemblyReferenceHandleCollection AssemblyReferences => default;

	public TypeDefinitionHandleCollection TypeDefinitions => default;

	public TypeReferenceHandleCollection TypeReferences => default;

	public CustomAttributeHandleCollection CustomAttributes => default;

	public DeclarativeSecurityAttributeHandleCollection DeclarativeSecurityAttributes => default;

	public MemberReferenceHandleCollection MemberReferences => default;

	public ManifestResourceHandleCollection ManifestResources => default;

	public AssemblyFileHandleCollection AssemblyFiles => default;

	public ExportedTypeHandleCollection ExportedTypes => default;

	public MethodDefinitionHandleCollection MethodDefinitions => default;

	public FieldDefinitionHandleCollection FieldDefinitions => default;

	public EventDefinitionHandleCollection EventDefinitions => default;

	public PropertyDefinitionHandleCollection PropertyDefinitions => default;

	public DocumentHandleCollection Documents => default;

	public MethodDebugInformationHandleCollection MethodDebugInformation => default;

	public LocalScopeHandleCollection LocalScopes => default;

	public LocalVariableHandleCollection LocalVariables => default;

	public LocalConstantHandleCollection LocalConstants => default;

	public ImportScopeCollection ImportScopes => default;

	public CustomDebugInformationHandleCollection CustomDebugInformation => default;

	internal AssemblyName GetAssemblyName(StringHandle nameHandle, Version version, StringHandle cultureHandle, BlobHandle publicKeyOrTokenHandle, AssemblyHashAlgorithm assemblyHashAlgorithm, AssemblyFlags flags)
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

	public unsafe MetadataReader(byte* metadata, int length)
	{
	}

	public unsafe MetadataReader(byte* metadata, int length, MetadataReaderOptions options)
	{
	}

	public unsafe MetadataReader(byte* metadata, int length, MetadataReaderOptions options, MetadataStringDecoder? utf8Decoder)
	{
	}

	internal unsafe MetadataReader(byte* metadata, int length, MetadataReaderOptions options, MetadataStringDecoder? utf8Decoder, object? memoryOwner)
	{
	}

	private void ReadMetadataHeader(ref BlobReader memReader, out string versionString)
	{
		versionString = null;
	}

	private MetadataKind GetMetadataKind(string versionString)
	{
		return MetadataKind.Ecma335;
	}

	private StreamHeader[] ReadStreamHeaders(ref BlobReader memReader)
	{
		return null;
	}

	private void InitializeStreamReaders(in MemoryBlock metadataRoot, StreamHeader[] streamHeaders, out MetadataStreamKind metadataStreamKind, out MemoryBlock metadataTableStream, out MemoryBlock standalonePdbStream)
	{
		metadataStreamKind = default;
		metadataTableStream = default;
		standalonePdbStream = default;
	}

	private void ReadMetadataTableHeader(ref BlobReader reader, out HeapSizes heapSizes, out int[] metadataTableRowCounts, out TableMask sortedTables)
	{
		heapSizes = default;
		metadataTableRowCounts = null;
		sortedTables = default;
	}

	private static int[] ReadMetadataTableRowCounts(ref BlobReader memReader, ulong presentTableMask)
	{
		return null;
	}

	internal static void ReadStandalonePortablePdbStream(MemoryBlock pdbStreamBlock, int pdbStreamOffset, out DebugMetadataHeader debugMetadataHeader, out int[] externalTableRowCounts)
	{
		debugMetadataHeader = null;
		externalTableRowCounts = null;
	}

	private int GetReferenceSize(int[] rowCounts, TableIndex index)
	{
		return 0;
	}

	private void InitializeTableReaders(MemoryBlock metadataTablesMemoryBlock, HeapSizes heapSizes, int[] rowCounts, int[] externalRowCountsOpt)
	{
	}

	private static int[] CombineRowCounts(int[] local, int[] external, TableIndex firstLocalTableIndex)
	{
		return null;
	}

	private int ComputeCodedTokenSize(int largeRowSize, int[] rowCounts, TableMask tablesReferenced)
	{
		return 0;
	}

	private bool IsDeclaredSorted(TableMask index)
	{
		return false;
	}

	internal void GetFieldRange(TypeDefinitionHandle typeDef, out int firstFieldRowId, out int lastFieldRowId)
	{
		firstFieldRowId = default;
		lastFieldRowId = default;
	}

	internal void GetMethodRange(TypeDefinitionHandle typeDef, out int firstMethodRowId, out int lastMethodRowId)
	{
		firstMethodRowId = default;
		lastMethodRowId = default;
	}

	internal void GetEventRange(TypeDefinitionHandle typeDef, out int firstEventRowId, out int lastEventRowId)
	{
		firstEventRowId = default;
		lastEventRowId = default;
	}

	internal void GetPropertyRange(TypeDefinitionHandle typeDef, out int firstPropertyRowId, out int lastPropertyRowId)
	{
		firstPropertyRowId = default;
		lastPropertyRowId = default;
	}

	internal void GetParameterRange(MethodDefinitionHandle methodDef, out int firstParamRowId, out int lastParamRowId)
	{
		firstParamRowId = default;
		lastParamRowId = default;
	}

	internal void GetLocalVariableRange(LocalScopeHandle scope, out int firstVariableRowId, out int lastVariableRowId)
	{
		firstVariableRowId = default;
		lastVariableRowId = default;
	}

	internal void GetLocalConstantRange(LocalScopeHandle scope, out int firstConstantRowId, out int lastConstantRowId)
	{
		firstConstantRowId = default;
		lastConstantRowId = default;
	}

	public AssemblyDefinition GetAssemblyDefinition()
	{
		return default;
	}

	public string GetString(StringHandle handle)
	{
		return null;
	}

	public string GetString(NamespaceDefinitionHandle handle)
	{
		return null;
	}

	public byte[] GetBlobBytes(BlobHandle handle)
	{
		return null;
	}

	public ImmutableArray<byte> GetBlobContent(BlobHandle handle)
	{
		return default;
	}

	public BlobReader GetBlobReader(BlobHandle handle)
	{
		return default;
	}

	public BlobReader GetBlobReader(StringHandle handle)
	{
		return default;
	}

	public string GetUserString(UserStringHandle handle)
	{
		return null;
	}

	public Guid GetGuid(GuidHandle handle)
	{
		return default;
	}

	public ModuleDefinition GetModuleDefinition()
	{
		return default;
	}

	public AssemblyReference GetAssemblyReference(AssemblyReferenceHandle handle)
	{
		return default;
	}

	public TypeDefinition GetTypeDefinition(TypeDefinitionHandle handle)
	{
		return default;
	}

	public NamespaceDefinition GetNamespaceDefinitionRoot()
	{
		return default;
	}

	public NamespaceDefinition GetNamespaceDefinition(NamespaceDefinitionHandle handle)
	{
		return default;
	}

	private uint GetTypeDefTreatmentAndRowId(TypeDefinitionHandle handle)
	{
		return 0u;
	}

	public TypeReference GetTypeReference(TypeReferenceHandle handle)
	{
		return default;
	}

	private uint GetTypeRefTreatmentAndRowId(TypeReferenceHandle handle)
	{
		return 0u;
	}

	public ExportedType GetExportedType(ExportedTypeHandle handle)
	{
		return default;
	}

	public CustomAttributeHandleCollection GetCustomAttributes(EntityHandle handle)
	{
		return default;
	}

	public CustomAttribute GetCustomAttribute(CustomAttributeHandle handle)
	{
		return default;
	}

	private uint GetCustomAttributeTreatmentAndRowId(CustomAttributeHandle handle)
	{
		return 0u;
	}

	public DeclarativeSecurityAttribute GetDeclarativeSecurityAttribute(DeclarativeSecurityAttributeHandle handle)
	{
		return default;
	}

	public Constant GetConstant(ConstantHandle handle)
	{
		return default;
	}

	public MethodDefinition GetMethodDefinition(MethodDefinitionHandle handle)
	{
		return default;
	}

	private uint GetMethodDefTreatmentAndRowId(MethodDefinitionHandle handle)
	{
		return 0u;
	}

	public FieldDefinition GetFieldDefinition(FieldDefinitionHandle handle)
	{
		return default;
	}

	private uint GetFieldDefTreatmentAndRowId(FieldDefinitionHandle handle)
	{
		return 0u;
	}

	public PropertyDefinition GetPropertyDefinition(PropertyDefinitionHandle handle)
	{
		return default;
	}

	public EventDefinition GetEventDefinition(EventDefinitionHandle handle)
	{
		return default;
	}

	public MethodImplementation GetMethodImplementation(MethodImplementationHandle handle)
	{
		return default;
	}

	public MemberReference GetMemberReference(MemberReferenceHandle handle)
	{
		return default;
	}

	private uint GetMemberRefTreatmentAndRowId(MemberReferenceHandle handle)
	{
		return 0u;
	}

	public MethodSpecification GetMethodSpecification(MethodSpecificationHandle handle)
	{
		return default;
	}

	public Parameter GetParameter(ParameterHandle handle)
	{
		return default;
	}

	public GenericParameter GetGenericParameter(GenericParameterHandle handle)
	{
		return default;
	}

	public GenericParameterConstraint GetGenericParameterConstraint(GenericParameterConstraintHandle handle)
	{
		return default;
	}

	public ManifestResource GetManifestResource(ManifestResourceHandle handle)
	{
		return default;
	}

	public AssemblyFile GetAssemblyFile(AssemblyFileHandle handle)
	{
		return default;
	}

	public StandaloneSignature GetStandaloneSignature(StandaloneSignatureHandle handle)
	{
		return default;
	}

	public TypeSpecification GetTypeSpecification(TypeSpecificationHandle handle)
	{
		return default;
	}

	public ModuleReference GetModuleReference(ModuleReferenceHandle handle)
	{
		return default;
	}

	public InterfaceImplementation GetInterfaceImplementation(InterfaceImplementationHandle handle)
	{
		return default;
	}

	internal TypeDefinitionHandle GetDeclaringType(MethodDefinitionHandle methodDef)
	{
		return default;
	}

	internal TypeDefinitionHandle GetDeclaringType(FieldDefinitionHandle fieldDef)
	{
		return default;
	}

	public string GetString(DocumentNameBlobHandle handle)
	{
		return null;
	}

	public Document GetDocument(DocumentHandle handle)
	{
		return default;
	}

	public MethodDebugInformation GetMethodDebugInformation(MethodDebugInformationHandle handle)
	{
		return default;
	}

	public MethodDebugInformation GetMethodDebugInformation(MethodDefinitionHandle handle)
	{
		return default;
	}

	public LocalScope GetLocalScope(LocalScopeHandle handle)
	{
		return default;
	}

	public LocalVariable GetLocalVariable(LocalVariableHandle handle)
	{
		return default;
	}

	public LocalConstant GetLocalConstant(LocalConstantHandle handle)
	{
		return default;
	}

	public ImportScope GetImportScope(ImportScopeHandle handle)
	{
		return default;
	}

	public CustomDebugInformation GetCustomDebugInformation(CustomDebugInformationHandle handle)
	{
		return default;
	}

	public CustomDebugInformationHandleCollection GetCustomDebugInformation(EntityHandle handle)
	{
		return default;
	}

	public LocalScopeHandleCollection GetLocalScopes(MethodDefinitionHandle handle)
	{
		return default;
	}

	public LocalScopeHandleCollection GetLocalScopes(MethodDebugInformationHandle handle)
	{
		return default;
	}

	private void InitializeNestedTypesMap()
	{
	}

	internal ImmutableArray<TypeDefinitionHandle> GetNestedTypes(TypeDefinitionHandle typeDef)
	{
		return default;
	}

	private TypeDefTreatment GetWellKnownTypeDefinitionTreatment(TypeDefinitionHandle typeDef)
	{
		return TypeDefTreatment.None;
	}

	private int GetProjectionIndexForTypeReference(TypeReferenceHandle typeRef, out bool isIDisposable)
	{
		isIDisposable = default;
		return 0;
	}

	internal static AssemblyReferenceHandle GetProjectedAssemblyRef(int projectionIndex)
	{
		return default;
	}

	internal static StringHandle GetProjectedName(int projectionIndex)
	{
		return default;
	}

	internal static StringHandle GetProjectedNamespace(int projectionIndex)
	{
		return default;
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

	private uint CalculateMethodDefTreatmentAndRowId(MethodDefinitionHandle methodDef)
	{
		return 0u;
	}

	private MethodDefTreatment GetMethodTreatmentFromCustomAttributes(MethodDefinitionHandle methodDef)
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
		isIDisposable = default;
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
		namespaceName = default;
		typeName = default;
		return false;
	}

	private EntityHandle GetAttributeTypeRaw(CustomAttributeHandle handle)
	{
		return default;
	}
}
