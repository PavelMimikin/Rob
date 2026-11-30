using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class StreamMemoryBlockProvider : System.Reflection.Internal.MemoryBlockProvider
	{
		internal const int MemoryMapThreshold = 16384;

		private Stream _stream;

		private readonly object _streamGuard;

		private readonly bool _leaveOpen;

		private bool _useMemoryMap;

		private readonly bool _isFileStream;

		private readonly long _imageStart;

		private readonly int _imageSize;

		private IDisposable _lazyMemoryMap;

		public override int Size
		{
			get
			{
				return 0;
			}
		}

		public StreamMemoryBlockProvider(Stream stream, long imageStart, int imageSize, bool isFileStream, bool leaveOpen)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		internal static System.Reflection.Internal.NativeHeapMemoryBlock ReadMemoryBlockNoLock(Stream stream, bool isFileStream, long start, int size)
		{
			return null;
		}

		protected override System.Reflection.Internal.AbstractMemoryBlock GetMemoryBlockImpl(int start, int size)
		{
			return null;
		}

		public override Stream GetStream(out System.Reflection.Internal.StreamConstraints constraints)
		{
			constraints = default(System.Reflection.Internal.StreamConstraints);
			return null;
		}

		private bool TryCreateMemoryMappedFileBlock(long start, int size, [NotNullWhen(true)] out System.Reflection.Internal.MemoryMappedFileBlock block)
		{
			block = null;
			return false;
		}
	}
}
