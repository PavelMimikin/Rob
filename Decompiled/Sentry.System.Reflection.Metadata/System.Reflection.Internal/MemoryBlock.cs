using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal readonly struct MemoryBlock
{
	internal enum FastComparisonResult
	{
		Equal,
		BytesStartWithText,
		TextStartsWithBytes,
		Unequal,
		Inconclusive
	}

	internal unsafe readonly byte* Pointer = null;

	internal readonly int Length = 0;

	internal unsafe MemoryBlock(byte* buffer, int length)
	{
	}

	internal unsafe static MemoryBlock CreateChecked(byte* buffer, int length)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void CheckBounds(int offset, int byteCount)
	{
	}

	internal byte[]? ToArray()
	{
		return null;
	}

	private string GetDebuggerDisplay()
	{
		return null;
	}

	internal string GetDebuggerDisplay(out int displayedBytes)
	{
		displayedBytes = default;
		return null;
	}

	internal string GetDebuggerDisplay(int offset)
	{
		return null;
	}

	internal MemoryBlock GetMemoryBlockAt(int offset, int length)
	{
		return default;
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
		numberOfBytesRead = default;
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
		return default;
	}

	internal string PeekUtf16(int offset, int byteCount)
	{
		return null;
	}

	internal string PeekUtf8(int offset, int byteCount)
	{
		return null;
	}

	internal string PeekUtf8NullTerminated(int offset, byte[]? prefix, MetadataStringDecoder utf8Decoder, out int numberOfBytesRead, char terminator = '\0')
	{
		numberOfBytesRead = default;
		return null;
	}

	internal int GetUtf8NullTerminatedLength(int offset, out int numberOfBytesRead, char terminator = '\0')
	{
		numberOfBytesRead = default;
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
		firstDifferenceIndex = default;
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
		startRowNumber = default;
		endRowNumber = default;
	}

	internal void BinarySearchReferenceRange(int[] ptrTable, int rowSize, int referenceOffset, uint referenceValue, bool isReferenceSmall, out int startRowNumber, out int endRowNumber)
	{
		startRowNumber = default;
		endRowNumber = default;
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
		offset = default;
		size = default;
		return false;
	}
}
