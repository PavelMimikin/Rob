using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace System.Reflection.Internal;

internal sealed class StreamMemoryBlockProvider : MemoryBlockProvider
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

	public override int Size => 0;

	public StreamMemoryBlockProvider(Stream stream, long imageStart, int imageSize, bool isFileStream, bool leaveOpen)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	internal static NativeHeapMemoryBlock ReadMemoryBlockNoLock(Stream stream, bool isFileStream, long start, int size)
	{
		return null;
	}

	protected override AbstractMemoryBlock GetMemoryBlockImpl(int start, int size)
	{
		return null;
	}

	public override Stream GetStream(out StreamConstraints constraints)
	{
		constraints = default;
		return null;
	}

	private bool TryCreateMemoryMappedFileBlock(long start, int size, [NotNullWhen(true)] out MemoryMappedFileBlock block)
	{
		block = null;
		return false;
	}
}
