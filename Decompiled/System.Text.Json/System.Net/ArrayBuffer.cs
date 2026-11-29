using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Net;

[StructLayout(LayoutKind.Auto)]
internal struct ArrayBuffer(int initialSize, bool usePool = false) : IDisposable
{
	private readonly bool _usePool = false;

	private byte[] _bytes = null;

	private int _activeStart = 0;

	private int _availableStart = 0;

	public int ActiveLength => 0;

	public Span<byte> ActiveSpan => default;

	public int AvailableLength => 0;

	public Span<byte> AvailableSpan => default;

	public Memory<byte> AvailableMemory => default;

	public void Dispose()
	{
	}

	public void ClearAndReturnBuffer()
	{
	}

	public void Commit(int byteCount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void EnsureAvailableSpace(int byteCount)
	{
	}

	private void EnsureAvailableSpaceCore(int byteCount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ReturnBufferIfPooled(byte[] buffer)
	{
	}
}
