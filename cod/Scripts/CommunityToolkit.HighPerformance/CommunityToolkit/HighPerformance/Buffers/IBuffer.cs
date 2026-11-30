using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Buffers
{
	[NullableContext(2)]
	public interface IBuffer<T> : IBufferWriter<T>
	{
		[Nullable(new byte[] { 0, 1 })]
		ReadOnlyMemory<T> WrittenMemory { get; }

		[Nullable(new byte[] { 0, 1 })]
		ReadOnlySpan<T> WrittenSpan { get; }

		int WrittenCount { get; }

		int Capacity { get; }

		int FreeCapacity { get; }

		void Clear();
	}
}
