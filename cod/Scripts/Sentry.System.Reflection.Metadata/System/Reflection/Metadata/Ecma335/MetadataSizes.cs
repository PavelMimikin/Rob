using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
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

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<int> _003CHeapSizes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<int> _003CRowCounts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly System.Collections.Immutable.ImmutableArray<int> _003CExternalRowCounts_003Ek__BackingField;

		internal readonly ulong PresentTablesMask;

		internal readonly ulong ExternalTablesMask;

		internal readonly int MetadataStreamStorageSize;

		internal readonly int MetadataTableStreamSize;

		internal readonly int StandalonePdbStreamSize;

		internal const int PdbIdSize = 20;

		public System.Collections.Immutable.ImmutableArray<int> HeapSizes
		{
			[CompilerGenerated]
			get
			{
				return _003CHeapSizes_003Ek__BackingField;
			}
		}

		public System.Collections.Immutable.ImmutableArray<int> RowCounts
		{
			[CompilerGenerated]
			get
			{
				return _003CRowCounts_003Ek__BackingField;
			}
		}

		public System.Collections.Immutable.ImmutableArray<int> ExternalRowCounts
		{
			[CompilerGenerated]
			get
			{
				return _003CExternalRowCounts_003Ek__BackingField;
			}
		}

		internal bool IsStandaloneDebugMetadata
		{
			get
			{
				return false;
			}
		}

		internal int MetadataHeaderSize
		{
			get
			{
				return 0;
			}
		}

		internal int MetadataSize
		{
			get
			{
				return 0;
			}
		}

		internal MetadataSizes(System.Collections.Immutable.ImmutableArray<int> rowCounts, System.Collections.Immutable.ImmutableArray<int> externalRowCounts, System.Collections.Immutable.ImmutableArray<int> heapSizes, int metadataVersionByteCount, bool isStandaloneDebugMetadata)
		{
		}

		internal bool IsPresent(System.Reflection.Metadata.Ecma335.TableIndex table)
		{
			return false;
		}

		[NullableContext(1)]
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

		private static ulong ComputeNonEmptyTableMask(System.Collections.Immutable.ImmutableArray<int> rowCounts)
		{
			return 0uL;
		}

		private int GetTableSize(System.Reflection.Metadata.Ecma335.TableIndex index, int rowSize)
		{
			return 0;
		}

		private bool IsReferenceSmall(int tagBitSize, params System.Reflection.Metadata.Ecma335.TableIndex[] tables)
		{
			return false;
		}

		private bool ReferenceFits(int bitCount, System.Reflection.Metadata.Ecma335.TableIndex[] tables)
		{
			return false;
		}
	}
}
