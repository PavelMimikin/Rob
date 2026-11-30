using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Memory.Views
{
	internal sealed class MemoryDebugView2D<T>
	{
		[Nullable(new byte[] { 2, 1 })]
		[CompilerGenerated]
		private readonly T[,] _003CItems_003Ek__BackingField;

		[Nullable(new byte[] { 2, 1 })]
		[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
		public T[,] Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public MemoryDebugView2D([Nullable(new byte[] { 0, 1 })] Memory2D<T> memory)
		{
		}

		public MemoryDebugView2D([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory2D<T> memory)
		{
		}

		public MemoryDebugView2D([Nullable(new byte[] { 0, 1 })] Span2D<T> span)
		{
		}

		public MemoryDebugView2D([Nullable(new byte[] { 0, 1 })] ReadOnlySpan2D<T> span)
		{
		}
	}
}
