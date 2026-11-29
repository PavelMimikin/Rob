using System.Collections.Generic;
using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal sealed class MetadataBuilder
{
	private struct AssemblyRefTableRow
	{
		public Version Version;

		public BlobHandle PublicKeyToken;

		public StringHandle Name;

		public StringHandle Culture;

		public uint Flags;

		public BlobHandle HashValue;
	}

	private struct ModuleRow
	{
		public ushort Generation;

		public StringHandle Name;

		public GuidHandle ModuleVersionId;

		public GuidHandle EncId;

		public GuidHandle EncBaseId;
	}

	private struct AssemblyRow
	{
		public uint HashAlgorithm;

		public Version Version;

		public ushort Flags;

		public BlobHandle AssemblyKey;

		public StringHandle AssemblyName;

		public StringHandle AssemblyCulture;
	}

	private struct ClassLayoutRow
	{
		public ushort PackingSize;

		public uint ClassSize;

		public int Parent;
	}

	private struct ConstantRow
	{
		public byte Type;

		public int Parent;

		public BlobHandle Value;
	}

	private struct CustomAttributeRow
	{
		public int Parent;

		public int Type;

		public BlobHandle Value;
	}

	private struct DeclSecurityRow
	{
		public ushort Action;

		public int Parent;

		public BlobHandle PermissionSet;
	}

	private struct EncLogRow
	{
		public int Token;

		public byte FuncCode;
	}

	private struct EncMapRow
	{
		public int Token;
	}

	private struct EventRow
	{
		public ushort EventFlags;

		public StringHandle Name;

		public int EventType;
	}

	private struct EventMapRow
	{
		public int Parent;

		public int EventList;
	}

	private struct ExportedTypeRow
	{
		public uint Flags;

		public int TypeDefId;

		public StringHandle TypeName;

		public StringHandle TypeNamespace;

		public int Implementation;
	}

	private struct FieldLayoutRow
	{
		public int Offset;

		public int Field;
	}

	private struct FieldMarshalRow
	{
		public int Parent;

		public BlobHandle NativeType;
	}

	private struct FieldRvaRow
	{
		public int Offset;

		public int Field;
	}

	private struct FieldDefRow
	{
		public ushort Flags;

		public StringHandle Name;

		public BlobHandle Signature;
	}

	private struct FileTableRow
	{
		public uint Flags;

		public StringHandle FileName;

		public BlobHandle HashValue;
	}

	private struct GenericParamConstraintRow
	{
		public int Owner;

		public int Constraint;
	}

	private struct GenericParamRow
	{
		public ushort Number;

		public ushort Flags;

		public int Owner;

		public StringHandle Name;
	}

	private struct ImplMapRow
	{
		public ushort MappingFlags;

		public int MemberForwarded;

		public StringHandle ImportName;

		public int ImportScope;
	}

	private struct InterfaceImplRow
	{
		public int Class;

		public int Interface;
	}

	private struct ManifestResourceRow
	{
		public uint Offset;

		public uint Flags;

		public StringHandle Name;

		public int Implementation;
	}

	private struct MemberRefRow
	{
		public int Class;

		public StringHandle Name;

		public BlobHandle Signature;
	}

	private struct MethodImplRow
	{
		public int Class;

		public int MethodBody;

		public int MethodDecl;
	}

	private struct MethodSemanticsRow
	{
		public ushort Semantic;

		public int Method;

		public int Association;
	}

	private struct MethodSpecRow
	{
		public int Method;

		public BlobHandle Instantiation;
	}

	private struct MethodRow
	{
		public int BodyOffset;

		public ushort ImplFlags;

		public ushort Flags;

		public StringHandle Name;

		public BlobHandle Signature;

		public int ParamList;
	}

	private struct ModuleRefRow
	{
		public StringHandle Name;
	}

	private struct NestedClassRow
	{
		public int NestedClass;

		public int EnclosingClass;
	}

	private struct ParamRow
	{
		public ushort Flags;

		public ushort Sequence;

		public StringHandle Name;
	}

	private struct PropertyMapRow
	{
		public int Parent;

		public int PropertyList;
	}

	private struct PropertyRow
	{
		public ushort PropFlags;

		public StringHandle Name;

		public BlobHandle Type;
	}

	private struct TypeDefRow
	{
		public uint Flags;

		public StringHandle Name;

		public StringHandle Namespace;

		public int Extends;

		public int FieldList;

		public int MethodList;
	}

	private struct TypeRefRow
	{
		public int ResolutionScope;

		public StringHandle Name;

		public StringHandle Namespace;
	}

	private struct TypeSpecRow
	{
		public BlobHandle Signature;
	}

	private struct StandaloneSigRow
	{
		public BlobHandle Signature;
	}

	private struct DocumentRow
	{
		public BlobHandle Name;

		public GuidHandle HashAlgorithm;

		public BlobHandle Hash;

		public GuidHandle Language;
	}

	private struct MethodDebugInformationRow
	{
		public int Document;

		public BlobHandle SequencePoints;
	}

	private struct LocalScopeRow
	{
		public int Method;

		public int ImportScope;

		public int VariableList;

		public int ConstantList;

		public int StartOffset;

		public int Length;
	}

	private struct LocalVariableRow
	{
		public ushort Attributes;

		public ushort Index;

		public StringHandle Name;
	}

	private struct LocalConstantRow
	{
		public StringHandle Name;

		public BlobHandle Signature;
	}

	private struct ImportScopeRow
	{
		public int Parent;

		public BlobHandle Imports;
	}

	private struct StateMachineMethodRow
	{
		public int MoveNextMethod;

		public int KickoffMethod;
	}

	private struct CustomDebugInformationRow
	{
		public int Parent;

		public GuidHandle Kind;

		public BlobHandle Value;
	}

	private sealed class HeapBlobBuilder : BlobBuilder
	{
		private int _capacityExpansion;

		public HeapBlobBuilder(int capacity)
			: base(0)
		{
		}

		protected override BlobBuilder AllocateChunk(int minimalSize)
		{
			return null;
		}

		internal void SetCapacity(int capacity)
		{
		}
	}

	private sealed class SuffixSort : IComparer<KeyValuePair<string, StringHandle>>
	{
		internal static SuffixSort Instance;

		public int Compare(KeyValuePair<string, StringHandle> xPair, KeyValuePair<string, StringHandle> yPair)
		{
			return 0;
		}
	}

	private const byte MetadataFormatMajorVersion = 2;

	private const byte MetadataFormatMinorVersion = 0;

	private ModuleRow? _moduleRow;

	private AssemblyRow? _assemblyRow;

	private readonly List<ClassLayoutRow> _classLayoutTable;

	private readonly List<ConstantRow> _constantTable;

	private int _constantTableLastParent;

	private bool _constantTableNeedsSorting;

	private readonly List<CustomAttributeRow> _customAttributeTable;

	private int _customAttributeTableLastParent;

	private bool _customAttributeTableNeedsSorting;

	private readonly List<DeclSecurityRow> _declSecurityTable;

	private int _declSecurityTableLastParent;

	private bool _declSecurityTableNeedsSorting;

	private readonly List<EncLogRow> _encLogTable;

	private readonly List<EncMapRow> _encMapTable;

	private readonly List<EventRow> _eventTable;

	private readonly List<EventMapRow> _eventMapTable;

	private readonly List<ExportedTypeRow> _exportedTypeTable;

	private readonly List<FieldLayoutRow> _fieldLayoutTable;

	private readonly List<FieldMarshalRow> _fieldMarshalTable;

	private int _fieldMarshalTableLastParent;

	private bool _fieldMarshalTableNeedsSorting;

	private readonly List<FieldRvaRow> _fieldRvaTable;

	private readonly List<FieldDefRow> _fieldTable;

	private readonly List<FileTableRow> _fileTable;

	private readonly List<GenericParamConstraintRow> _genericParamConstraintTable;

	private readonly List<GenericParamRow> _genericParamTable;

	private readonly List<ImplMapRow> _implMapTable;

	private readonly List<InterfaceImplRow> _interfaceImplTable;

	private readonly List<ManifestResourceRow> _manifestResourceTable;

	private readonly List<MemberRefRow> _memberRefTable;

	private readonly List<MethodImplRow> _methodImplTable;

	private readonly List<MethodSemanticsRow> _methodSemanticsTable;

	private int _methodSemanticsTableLastAssociation;

	private bool _methodSemanticsTableNeedsSorting;

	private readonly List<MethodSpecRow> _methodSpecTable;

	private readonly List<MethodRow> _methodDefTable;

	private readonly List<ModuleRefRow> _moduleRefTable;

	private readonly List<NestedClassRow> _nestedClassTable;

	private readonly List<ParamRow> _paramTable;

	private readonly List<PropertyMapRow> _propertyMapTable;

	private readonly List<PropertyRow> _propertyTable;

	private readonly List<TypeDefRow> _typeDefTable;

	private readonly List<TypeRefRow> _typeRefTable;

	private readonly List<TypeSpecRow> _typeSpecTable;

	private readonly List<AssemblyRefTableRow> _assemblyRefTable;

	private readonly List<StandaloneSigRow> _standAloneSigTable;

	private readonly List<DocumentRow> _documentTable;

	private readonly List<MethodDebugInformationRow> _methodDebugInformationTable;

	private readonly List<LocalScopeRow> _localScopeTable;

	private readonly List<LocalVariableRow> _localVariableTable;

	private readonly List<LocalConstantRow> _localConstantTable;

	private readonly List<ImportScopeRow> _importScopeTable;

	private readonly List<StateMachineMethodRow> _stateMachineMethodTable;

	private readonly List<CustomDebugInformationRow> _customDebugInformationTable;

	private const int UserStringHeapSizeLimit = 16777216;

	private readonly Dictionary<string, UserStringHandle> _userStrings;

	private readonly HeapBlobBuilder _userStringBuilder;

	private readonly int _userStringHeapStartOffset;

	private readonly Dictionary<string, StringHandle> _strings;

	private readonly int _stringHeapStartOffset;

	private int _stringHeapCapacity;

	private readonly Dictionary<ImmutableArray<byte>, BlobHandle> _blobs;

	private readonly int _blobHeapStartOffset;

	private int _blobHeapSize;

	private readonly Dictionary<Guid, GuidHandle> _guids;

	private readonly HeapBlobBuilder _guidBuilder;

	internal SerializedMetadata GetSerializedMetadata(ImmutableArray<int> externalRowCounts, int metadataVersionByteCount, bool isStandaloneDebugMetadata)
	{
		return null;
	}

	internal static void SerializeMetadataHeader(BlobBuilder builder, string metadataVersion, MetadataSizes sizes)
	{
	}

	private static void SerializeStreamHeader(ref int offsetFromStartOfMetadata, int alignedStreamSize, string streamName, BlobBuilder builder)
	{
	}

	public void SetCapacity(TableIndex table, int rowCount)
	{
	}

	private static void SetTableCapacity<T>(List<T> table, int rowCount) where T : notnull
	{
	}

	public int GetRowCount(TableIndex table)
	{
		return 0;
	}

	public ImmutableArray<int> GetRowCounts()
	{
		return default;
	}

	public ModuleDefinitionHandle AddModule(int generation, StringHandle moduleName, GuidHandle mvid, GuidHandle encId, GuidHandle encBaseId)
	{
		return default;
	}

	public AssemblyDefinitionHandle AddAssembly(StringHandle name, Version version, StringHandle culture, BlobHandle publicKey, AssemblyFlags flags, AssemblyHashAlgorithm hashAlgorithm)
	{
		return default;
	}

	public AssemblyReferenceHandle AddAssemblyReference(StringHandle name, Version version, StringHandle culture, BlobHandle publicKeyOrToken, AssemblyFlags flags, BlobHandle hashValue)
	{
		return default;
	}

	public TypeDefinitionHandle AddTypeDefinition(TypeAttributes attributes, StringHandle @namespace, StringHandle name, EntityHandle baseType, FieldDefinitionHandle fieldList, MethodDefinitionHandle methodList)
	{
		return default;
	}

	public void AddTypeLayout(TypeDefinitionHandle type, ushort packingSize, uint size)
	{
	}

	public InterfaceImplementationHandle AddInterfaceImplementation(TypeDefinitionHandle type, EntityHandle implementedInterface)
	{
		return default;
	}

	public void AddNestedType(TypeDefinitionHandle type, TypeDefinitionHandle enclosingType)
	{
	}

	public TypeReferenceHandle AddTypeReference(EntityHandle resolutionScope, StringHandle @namespace, StringHandle name)
	{
		return default;
	}

	public TypeSpecificationHandle AddTypeSpecification(BlobHandle signature)
	{
		return default;
	}

	public StandaloneSignatureHandle AddStandaloneSignature(BlobHandle signature)
	{
		return default;
	}

	public PropertyDefinitionHandle AddProperty(PropertyAttributes attributes, StringHandle name, BlobHandle signature)
	{
		return default;
	}

	public void AddPropertyMap(TypeDefinitionHandle declaringType, PropertyDefinitionHandle propertyList)
	{
	}

	public EventDefinitionHandle AddEvent(EventAttributes attributes, StringHandle name, EntityHandle type)
	{
		return default;
	}

	public void AddEventMap(TypeDefinitionHandle declaringType, EventDefinitionHandle eventList)
	{
	}

	public ConstantHandle AddConstant(EntityHandle parent, object? value)
	{
		return default;
	}

	public void AddMethodSemantics(EntityHandle association, MethodSemanticsAttributes semantics, MethodDefinitionHandle methodDefinition)
	{
	}

	public CustomAttributeHandle AddCustomAttribute(EntityHandle parent, EntityHandle constructor, BlobHandle value)
	{
		return default;
	}

	public MethodSpecificationHandle AddMethodSpecification(EntityHandle method, BlobHandle instantiation)
	{
		return default;
	}

	public ModuleReferenceHandle AddModuleReference(StringHandle moduleName)
	{
		return default;
	}

	public ParameterHandle AddParameter(ParameterAttributes attributes, StringHandle name, int sequenceNumber)
	{
		return default;
	}

	public GenericParameterHandle AddGenericParameter(EntityHandle parent, GenericParameterAttributes attributes, StringHandle name, int index)
	{
		return default;
	}

	public GenericParameterConstraintHandle AddGenericParameterConstraint(GenericParameterHandle genericParameter, EntityHandle constraint)
	{
		return default;
	}

	public FieldDefinitionHandle AddFieldDefinition(FieldAttributes attributes, StringHandle name, BlobHandle signature)
	{
		return default;
	}

	public void AddFieldLayout(FieldDefinitionHandle field, int offset)
	{
	}

	public void AddMarshallingDescriptor(EntityHandle parent, BlobHandle descriptor)
	{
	}

	public void AddFieldRelativeVirtualAddress(FieldDefinitionHandle field, int offset)
	{
	}

	public MethodDefinitionHandle AddMethodDefinition(MethodAttributes attributes, MethodImplAttributes implAttributes, StringHandle name, BlobHandle signature, int bodyOffset, ParameterHandle parameterList)
	{
		return default;
	}

	public void AddMethodImport(MethodDefinitionHandle method, MethodImportAttributes attributes, StringHandle name, ModuleReferenceHandle module)
	{
	}

	public MethodImplementationHandle AddMethodImplementation(TypeDefinitionHandle type, EntityHandle methodBody, EntityHandle methodDeclaration)
	{
		return default;
	}

	public MemberReferenceHandle AddMemberReference(EntityHandle parent, StringHandle name, BlobHandle signature)
	{
		return default;
	}

	public ManifestResourceHandle AddManifestResource(ManifestResourceAttributes attributes, StringHandle name, EntityHandle implementation, uint offset)
	{
		return default;
	}

	public AssemblyFileHandle AddAssemblyFile(StringHandle name, BlobHandle hashValue, bool containsMetadata)
	{
		return default;
	}

	public ExportedTypeHandle AddExportedType(TypeAttributes attributes, StringHandle @namespace, StringHandle name, EntityHandle implementation, int typeDefinitionId)
	{
		return default;
	}

	public DeclarativeSecurityAttributeHandle AddDeclarativeSecurityAttribute(EntityHandle parent, DeclarativeSecurityAction action, BlobHandle permissionSet)
	{
		return default;
	}

	public void AddEncLogEntry(EntityHandle entity, EditAndContinueOperation code)
	{
	}

	public void AddEncMapEntry(EntityHandle entity)
	{
	}

	public DocumentHandle AddDocument(BlobHandle name, GuidHandle hashAlgorithm, BlobHandle hash, GuidHandle language)
	{
		return default;
	}

	public MethodDebugInformationHandle AddMethodDebugInformation(DocumentHandle document, BlobHandle sequencePoints)
	{
		return default;
	}

	public LocalScopeHandle AddLocalScope(MethodDefinitionHandle method, ImportScopeHandle importScope, LocalVariableHandle variableList, LocalConstantHandle constantList, int startOffset, int length)
	{
		return default;
	}

	public LocalVariableHandle AddLocalVariable(LocalVariableAttributes attributes, int index, StringHandle name)
	{
		return default;
	}

	public LocalConstantHandle AddLocalConstant(StringHandle name, BlobHandle signature)
	{
		return default;
	}

	public ImportScopeHandle AddImportScope(ImportScopeHandle parentScope, BlobHandle imports)
	{
		return default;
	}

	public void AddStateMachineMethod(MethodDefinitionHandle moveNextMethod, MethodDefinitionHandle kickoffMethod)
	{
	}

	public CustomDebugInformationHandle AddCustomDebugInformation(EntityHandle parent, GuidHandle kind, BlobHandle value)
	{
		return default;
	}

	internal void ValidateOrder()
	{
	}

	private void ValidateClassLayoutTable()
	{
	}

	private void ValidateFieldLayoutTable()
	{
	}

	private void ValidateFieldRvaTable()
	{
	}

	private void ValidateGenericParamTable()
	{
	}

	private void ValidateGenericParamConstaintTable()
	{
	}

	private void ValidateImplMapTable()
	{
	}

	private void ValidateInterfaceImplTable()
	{
	}

	private void ValidateMethodImplTable()
	{
	}

	private void ValidateNestedClassTable()
	{
	}

	private void ValidateLocalScopeTable()
	{
	}

	private void ValidateStateMachineMethodTable()
	{
	}

	internal void SerializeMetadataTables(BlobBuilder writer, MetadataSizes metadataSizes, ImmutableArray<int> stringMap, int methodBodyStreamRva, int mappedFieldDataStreamRva)
	{
	}

	private void SerializeTablesHeader(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	internal void SerializeModuleTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeEncLogTable(BlobBuilder writer)
	{
	}

	private void SerializeEncMapTable(BlobBuilder writer)
	{
	}

	private void SerializeTypeRefTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeTypeDefTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeFieldTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeMethodDefTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes, int methodBodyStreamRva)
	{
	}

	private void SerializeParamTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeInterfaceImplTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeMemberRefTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeConstantTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeCustomAttributeTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeFieldMarshalTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeDeclSecurityTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeClassLayoutTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeFieldLayoutTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeStandAloneSigTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeEventMapTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeEventTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializePropertyMapTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializePropertyTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeMethodSemanticsTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeMethodImplTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeModuleRefTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeTypeSpecTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeImplMapTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeFieldRvaTable(BlobBuilder writer, MetadataSizes metadataSizes, int mappedFieldDataStreamRva)
	{
	}

	private void SerializeAssemblyTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeAssemblyRefTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeFileTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeExportedTypeTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeManifestResourceTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeNestedClassTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeGenericParamTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeGenericParamConstraintTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeMethodSpecTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeDocumentTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeMethodDebugInformationTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeLocalScopeTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeLocalVariableTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeLocalConstantTable(BlobBuilder writer, ImmutableArray<int> stringMap, MetadataSizes metadataSizes)
	{
	}

	private void SerializeImportScopeTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeStateMachineMethodTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	private void SerializeCustomDebugInformationTable(BlobBuilder writer, MetadataSizes metadataSizes)
	{
	}

	public MetadataBuilder(int userStringHeapStartOffset = 0, int stringHeapStartOffset = 0, int blobHeapStartOffset = 0, int guidHeapStartOffset = 0)
	{
	}

	public void SetCapacity(HeapIndex heap, int byteCount)
	{
	}

	internal int SerializeHandle(ImmutableArray<int> map, StringHandle handle)
	{
		return 0;
	}

	internal int SerializeHandle(BlobHandle handle)
	{
		return 0;
	}

	internal int SerializeHandle(GuidHandle handle)
	{
		return 0;
	}

	internal int SerializeHandle(UserStringHandle handle)
	{
		return 0;
	}

	public BlobHandle GetOrAddBlob(BlobBuilder value)
	{
		return default;
	}

	public BlobHandle GetOrAddBlob(byte[] value)
	{
		return default;
	}

	public BlobHandle GetOrAddBlob(ImmutableArray<byte> value)
	{
		return default;
	}

	public BlobHandle GetOrAddConstantBlob(object? value)
	{
		return default;
	}

	public BlobHandle GetOrAddBlobUTF16(string value)
	{
		return default;
	}

	public BlobHandle GetOrAddBlobUTF8(string value, bool allowUnpairedSurrogates = true)
	{
		return default;
	}

	public BlobHandle GetOrAddDocumentName(string value)
	{
		return default;
	}

	private static char ChooseSeparator(string str)
	{
		return '\0';
	}

	public GuidHandle GetOrAddGuid(Guid guid)
	{
		return default;
	}

	public ReservedBlob<GuidHandle> ReserveGuid()
	{
		return default;
	}

	private GuidHandle GetNewGuidHandle()
	{
		return default;
	}

	public StringHandle GetOrAddString(string value)
	{
		return default;
	}

	public ReservedBlob<UserStringHandle> ReserveUserString(int length)
	{
		return default;
	}

	public UserStringHandle GetOrAddUserString(string value)
	{
		return default;
	}

	private UserStringHandle GetNewUserStringHandle()
	{
		return default;
	}

	private static ImmutableArray<int> SerializeStringHeap(BlobBuilder heapBuilder, Dictionary<string, StringHandle> strings, int stringHeapStartOffset)
	{
		return default;
	}

	internal void WriteHeapsTo(BlobBuilder builder, BlobBuilder stringHeap)
	{
	}

	private void WriteAlignedBlobHeap(BlobBuilder builder)
	{
	}

	private static void WriteAligned(BlobBuilder source, BlobBuilder target)
	{
	}
}
