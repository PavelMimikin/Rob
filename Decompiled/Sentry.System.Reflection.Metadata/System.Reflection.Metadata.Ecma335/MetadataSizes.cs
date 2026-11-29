using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal sealed class MetadataSizes
{
	private const int StreamAlignment = 4;

	internal const int MaxMetadataVersionByteCount = 254;

	internal readonly int MetadataVersionPaddedLength;

	internal const ulong SortedDebugTables = 55169095435288576uL;

	internal readonly bool IsEncDelta;

	internal readonly bool IsCompressed;

	internal readonly bool BlobReferenceIsSmall;

	internal readonly bool StringReferenceIsSmall;

	internal readonly bool GuidReferenceIsSmall;

	internal readonly bool CustomAttributeTypeCodedIndexIsSmall;

	internal readonly bool DeclSecurityCodedIndexIsSmall;

	internal readonly bool EventDefReferenceIsSmall;

	internal readonly bool FieldDefReferenceIsSmall;

	internal readonly bool GenericParamReferenceIsSmall;

	internal readonly bool HasConstantCodedIndexIsSmall;

	internal readonly bool HasCustomAttributeCodedIndexIsSmall;

	internal readonly bool HasFieldMarshalCodedIndexIsSmall;

	internal readonly bool HasSemanticsCodedIndexIsSmall;

	internal readonly bool ImplementationCodedIndexIsSmall;

	internal readonly bool MemberForwardedCodedIndexIsSmall;

	internal readonly bool MemberRefParentCodedIndexIsSmall;

	internal readonly bool MethodDefReferenceIsSmall;

	internal readonly bool MethodDefOrRefCodedIndexIsSmall;

	internal readonly bool ModuleRefReferenceIsSmall;

	internal readonly bool ParameterReferenceIsSmall;

	internal readonly bool PropertyDefReferenceIsSmall;

	internal readonly bool ResolutionScopeCodedIndexIsSmall;

	internal readonly bool TypeDefReferenceIsSmall;

	internal readonly bool TypeDefOrRefCodedIndexIsSmall;

	internal readonly bool TypeOrMethodDefCodedIndexIsSmall;

	internal readonly bool DocumentReferenceIsSmall;

	internal readonly bool LocalVariableReferenceIsSmall;

	internal readonly bool LocalConstantReferenceIsSmall;

	internal readonly bool ImportScopeReferenceIsSmall;

	internal readonly bool HasCustomDebugInformationCodedIndexIsSmall;

	internal readonly ulong PresentTablesMask;

	internal readonly ulong ExternalTablesMask;

	internal readonly int MetadataStreamStorageSize;

	internal readonly int MetadataTableStreamSize;

	internal readonly int StandalonePdbStreamSize;

	internal const int PdbIdSize = 20;

	public ImmutableArray<int> HeapSizes { get; }

	public ImmutableArray<int> RowCounts { get; }

	public ImmutableArray<int> ExternalRowCounts { get; }

	internal bool IsStandaloneDebugMetadata => false;

	internal int MetadataHeaderSize => 0;

	internal int MetadataSize => 0;

	internal MetadataSizes(ImmutableArray<int> rowCounts, ImmutableArray<int> externalRowCounts, ImmutableArray<int> heapSizes, int metadataVersionByteCount, bool isStandaloneDebugMetadata)
	{
	}

	internal bool IsPresent(TableIndex table)
	{
		return false;
	}

	internal static int GetMetadataStreamHeaderSize(string streamName)
	{
		return 0;
	}

	public int GetAlignedHeapSize(HeapIndex index)
	{
		return 0;
	}

	internal int CalculateTableStreamHeaderSize()
	{
		return 0;
	}

	internal int CalculateStandalonePdbStreamSize()
	{
		return 0;
	}

	private static ulong ComputeNonEmptyTableMask(ImmutableArray<int> rowCounts)
	{
		return 0uL;
	}

	private int GetTableSize(TableIndex index, int rowSize)
	{
		return 0;
	}

	private bool IsReferenceSmall(int tagBitSize, params TableIndex[] tables)
	{
		return false;
	}

	private bool ReferenceFits(int bitCount, TableIndex[] tables)
	{
		return false;
	}
}
