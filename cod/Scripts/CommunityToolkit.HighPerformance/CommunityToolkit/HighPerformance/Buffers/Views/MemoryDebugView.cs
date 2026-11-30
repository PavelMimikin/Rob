using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Buffers.Views
{
	internal sealed class MemoryDebugView<T>
	{
		[Nullable(new byte[] { 2, 1 })]
		[CompilerGenerated]
		private readonly T[] _003CItems_003Ek__BackingField;

		[Nullable(new byte[] { 2, 1 })]
		[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
		public T[] Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public MemoryDebugView([Nullable(new byte[] { 2, 1 })] ArrayPoolBufferWriter<T> arrayPoolBufferWriter)
		{
		}

		public MemoryDebugView([Nullable(new byte[] { 2, 1 })] MemoryBufferWriter<T> memoryBufferWriter)
		{
		}

		public MemoryDebugView([Nullable(new byte[] { 2, 1 })] MemoryOwner<T> memoryOwner)
		{
		}

		public MemoryDebugView([Nullable(new byte[] { 0, 1 })] SpanOwner<T> spanOwner)
		{
		}
	}
}
