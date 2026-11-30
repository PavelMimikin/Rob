using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using CommunityToolkit.HighPerformance.Buffers;

namespace CommunityToolkit.HighPerformance.Streams
{
	[IsReadOnly]
	internal struct ArrayBufferWriterOwner : IBufferWriter<byte>
	{
		[Nullable(1)]
		private readonly ArrayPoolBufferWriter<byte> writer;

		[NullableContext(1)]
		public ArrayBufferWriterOwner(ArrayPoolBufferWriter<byte> writer)
		{
			this.writer = null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Advance(int count)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Memory<byte> GetMemory(int sizeHint = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Memory<byte>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<byte> GetSpan(int sizeHint = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<byte>);
		}
	}
}
