using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Buffers.Internals
{
	[NullableContext(1)]
	[Nullable(new byte[] { 0, 1 })]
	internal sealed class RawObjectMemoryManager<T> : MemoryManager<T>
	{
		private readonly object instance;

		private readonly IntPtr offset;

		private readonly int length;

		public RawObjectMemoryManager(object instance, IntPtr offset, int length)
		{
		}

		public override Span<T> GetSpan()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<T>);
		}

		public override MemoryHandle Pin(int elementIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(MemoryHandle);
		}

		public override void Unpin()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForInvalidElementIndex()
		{
		}
	}
}
