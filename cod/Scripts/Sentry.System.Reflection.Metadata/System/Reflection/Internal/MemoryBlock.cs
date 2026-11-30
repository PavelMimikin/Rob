using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	[IsReadOnly]
	[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
	internal struct MemoryBlock
	{
		[NullableContext(0)]
		internal enum FastComparisonResult
		{
			Equal = 0,
			BytesStartWithText = 1,
			TextStartsWithBytes = 2,
			Unequal = 3,
			Inconclusive = 4
		}

		[Nullable(0)]
		internal unsafe readonly byte* Pointer;

		internal readonly int Length;

		[NullableContext(0)]
		internal unsafe MemoryBlock(byte* buffer, int length)
		{
			Pointer = null;
			Length = 0;
		}

		[NullableContext(0)]
		internal unsafe static System.Reflection.Internal.MemoryBlock CreateChecked(byte* buffer, int length)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void CheckBounds(int offset, int byteCount)
		{
		}

		[NullableContext(2)]
		internal byte[] ToArray()
		{
			return null;
		}

		private string GetDebuggerDisplay()
		{
			return null;
		}

		internal string GetDebuggerDisplay(out int displayedBytes)
		{
			displayedBytes = default(int);
			return null;
		}

		internal string GetDebuggerDisplay(int offset)
		{
			return null;
		}

		internal System.Reflection.Internal.MemoryBlock GetMemoryBlockAt(int offset, int length)
		{
			return default(System.Reflection.Internal.MemoryBlock);
		}

		internal byte PeekByte(int offset)
		{
			return 0;
		}

		internal int PeekInt32(int offset)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal uint PeekUInt32(int offset)
		{
			return 0u;
		}

		internal int PeekCompressedInteger(int offset, out int numberOfBytesRead)
		{
			numberOfBytesRead = default(int);
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ushort PeekUInt16(int offset)
		{
			return 0;
		}

		internal uint PeekTaggedReference(int offset, bool smallRefSize)
		{
			return 0u;
		}

		internal uint PeekReferenceUnchecked(int offset, bool smallRefSize)
		{
			return 0u;
		}

		internal int PeekReference(int offset, bool smallRefSize)
		{
			return 0;
		}

		internal int PeekHeapReference(int offset, bool smallRefSize)
		{
			return 0;
		}

		internal Guid PeekGuid(int offset)
		{
			return default(Guid);
		}

		internal string PeekUtf16(int offset, int byteCount)
		{
			return null;
		}

		internal string PeekUtf8(int offset, int byteCount)
		{
			return null;
		}

		internal string PeekUtf8NullTerminated(int offset, [Nullable(2)] byte[] prefix, MetadataStringDecoder utf8Decoder, out int numberOfBytesRead, char terminator = '\0')
		{
			numberOfBytesRead = default(int);
			return null;
		}

		internal int GetUtf8NullTerminatedLength(int offset, out int numberOfBytesRead, char terminator = '\0')
		{
			numberOfBytesRead = default(int);
			return 0;
		}

		internal int Utf8NullTerminatedOffsetOfAsciiChar(int startOffset, char asciiChar)
		{
			return 0;
		}

		internal bool Utf8NullTerminatedEquals(int offset, string text, MetadataStringDecoder utf8Decoder, char terminator, bool ignoreCase)
		{
			return false;
		}

		internal bool Utf8NullTerminatedStartsWith(int offset, string text, MetadataStringDecoder utf8Decoder, char terminator, bool ignoreCase)
		{
			return false;
		}

		internal FastComparisonResult Utf8NullTerminatedFastCompare(int offset, string text, int textStart, out int firstDifferenceIndex, char terminator, bool ignoreCase)
		{
			firstDifferenceIndex = default(int);
			return FastComparisonResult.Equal;
		}

		internal bool Utf8NullTerminatedStringStartsWithAsciiPrefix(int offset, string asciiPrefix)
		{
			return false;
		}

		internal int CompareUtf8NullTerminatedStringWithAsciiString(int offset, string asciiString)
		{
			return 0;
		}

		internal byte[] PeekBytes(int offset, int byteCount)
		{
			return null;
		}

		internal int IndexOf(byte b, int start)
		{
			return 0;
		}

		internal int IndexOfUnchecked(byte b, int start)
		{
			return 0;
		}

		internal int BinarySearch(string[] asciiKeys, int offset)
		{
			return 0;
		}

		internal int BinarySearchForSlot(int rowCount, int rowSize, int referenceListOffset, uint referenceValue, bool isReferenceSmall)
		{
			return 0;
		}

		internal int BinarySearchReference(int rowCount, int rowSize, int referenceOffset, uint referenceValue, bool isReferenceSmall)
		{
			return 0;
		}

		internal int BinarySearchReference(int[] ptrTable, int rowSize, int referenceOffset, uint referenceValue, bool isReferenceSmall)
		{
			return 0;
		}

		internal void BinarySearchReferenceRange(int rowCount, int rowSize, int referenceOffset, uint referenceValue, bool isReferenceSmall, out int startRowNumber, out int endRowNumber)
		{
			startRowNumber = default(int);
			endRowNumber = default(int);
		}

		internal void BinarySearchReferenceRange(int[] ptrTable, int rowSize, int referenceOffset, uint referenceValue, bool isReferenceSmall, out int startRowNumber, out int endRowNumber)
		{
			startRowNumber = default(int);
			endRowNumber = default(int);
		}

		internal int LinearSearchReference(int rowSize, int referenceOffset, uint referenceValue, bool isReferenceSmall)
		{
			return 0;
		}

		internal bool IsOrderedByReferenceAscending(int rowSize, int referenceOffset, bool isReferenceSmall)
		{
			return false;
		}

		internal int[] BuildPtrTable(int numberOfRows, int rowSize, int referenceOffset, bool isReferenceSmall)
		{
			return null;
		}

		private void ReadColumn(uint[] result, int rowSize, int referenceOffset, bool isReferenceSmall)
		{
		}

		internal bool PeekHeapValueOffsetAndSize(int index, out int offset, out int size)
		{
			offset = default(int);
			size = default(int);
			return false;
		}
	}
}
