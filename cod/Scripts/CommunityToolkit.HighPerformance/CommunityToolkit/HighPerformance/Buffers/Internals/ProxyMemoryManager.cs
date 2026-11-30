using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers.Internals.Interfaces;

namespace CommunityToolkit.HighPerformance.Buffers.Internals
{
	internal sealed class ProxyMemoryManager<TFrom, TTo> : MemoryManager<TTo>, IMemoryManager where TFrom : struct where TTo : struct
	{
		[Nullable(new byte[] { 1, 0 })]
		private readonly MemoryManager<TFrom> memoryManager;

		private readonly int offset;

		private readonly int length;

		public ProxyMemoryManager([Nullable(new byte[] { 1, 0 })] MemoryManager<TFrom> memoryManager, int offset, int length)
		{
			((MemoryManager<_003F>)(object)this)._002Ector();
		}

		public override Span<TTo> GetSpan()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<TTo>);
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

		public Memory<T> GetMemory<T>(int offset, int length) where T : struct
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<T>);
		}

		private static void ThrowArgumentExceptionForInvalidIndex()
		{
		}

		private static void ThrowArgumentExceptionForInvalidAlignment()
		{
		}
	}
}
