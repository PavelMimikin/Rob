using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class Throw
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidCast()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidArgument(string message, string parameterName)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidArgument_OffsetForVirtualHeapHandle()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static Exception InvalidArgument_UnexpectedHandleKind(System.Reflection.Metadata.HandleKind kind)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static Exception InvalidArgument_Handle(string parameterName)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void SignatureNotVarArg()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ControlFlowBuilderNotAvailable()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidOperationBuilderAlreadyLinked()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidOperation(string message)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidOperation_LabelNotMarked(int id)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void LabelDoesntBelongToBuilder(string parameterName)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void HeapHandleRequired()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void EntityOrUserStringHandleRequired()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidToken()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ArgumentNull(string parameterName)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ArgumentEmptyString(string parameterName)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ArgumentEmptyArray(string parameterName)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ValueArgumentNull()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void BuilderArgumentNull()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ArgumentOutOfRange(string parameterName)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ArgumentOutOfRange(string parameterName, string message)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void BlobTooLarge(string parameterName)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void IndexOutOfRange()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void TableIndexOutOfRange()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ValueArgumentOutOfRange()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void OutOfBounds()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void WriteOutOfBounds()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidCodedIndex()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidHandle()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidCompressedInteger()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidSerializedString()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ImageTooSmall()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ImageTooSmallOrContainsInvalidOffsetOrCount()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ReferenceOverflow()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void TableNotSorted(System.Reflection.Metadata.Ecma335.TableIndex tableIndex)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidOperation_TableNotSorted(System.Reflection.Metadata.Ecma335.TableIndex tableIndex)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void InvalidOperation_PEImageNotAvailable()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void TooManySubnamespaces()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void ValueOverflow()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void SequencePointValueOutOfRange()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void HeapSizeLimitExceeded(HeapIndex heap)
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DoesNotReturn]
		internal static void PEReaderDisposed()
		{
		}
	}
}
