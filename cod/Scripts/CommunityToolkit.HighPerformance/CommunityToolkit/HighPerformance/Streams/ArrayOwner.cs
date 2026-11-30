using System;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Streams
{
	[IsReadOnly]
	internal struct ArrayOwner : ISpanOwner
	{
		[Nullable(1)]
		private readonly byte[] array;

		private readonly int offset;

		private readonly int length;

		public static ArrayOwner Empty
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return default(ArrayOwner);
			}
		}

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
		public ArrayOwner(byte[] array, int offset, int length)
		{
			this.array = null;
			this.offset = 0;
			this.length = 0;
		}
	}
}
