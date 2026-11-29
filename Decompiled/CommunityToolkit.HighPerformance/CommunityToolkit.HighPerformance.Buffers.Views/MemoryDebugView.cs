using System.Diagnostics;

namespace CommunityToolkit.HighPerformance.Buffers.Views;

internal sealed class MemoryDebugView<T>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public T[]? Items { get; }

	public MemoryDebugView(ArrayPoolBufferWriter<T>? arrayPoolBufferWriter)
	{
	}

	public MemoryDebugView(MemoryBufferWriter<T>? memoryBufferWriter)
	{
	}

	public MemoryDebugView(MemoryOwner<T>? memoryOwner)
	{
	}

	public MemoryDebugView(SpanOwner<T> spanOwner)
	{
	}
}
