using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Streams
{
	[IsReadOnly]
	internal struct MemoryManagerOwner : ISpanOwner
	{
		[Nullable(1)]
		private readonly MemoryManager<byte> memoryManager;

		private readonly int offset;

		private readonly int length;

		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public Span<byte> Span
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Span<byte>);
			}
		}

		public Memory<byte> Memory
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Memory<byte>);
			}
		}

		[NullableContext(1)]
		public MemoryManagerOwner(MemoryManager<byte> memoryManager, int offset, int length)
		{
			this.memoryManager = null;
			this.offset = 0;
			this.length = 0;
		}
	}
}
