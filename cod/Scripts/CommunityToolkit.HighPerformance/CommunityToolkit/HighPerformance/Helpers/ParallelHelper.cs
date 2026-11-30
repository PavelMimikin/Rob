using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CommunityToolkit.HighPerformance.Helpers
{
	public static class ParallelHelper
	{
		[IsReadOnly]
		private struct ActionInvoker<TAction> where TAction : struct, IAction
		{
			private readonly int start;

			private readonly int end;

			private readonly int batchSize;

			private readonly TAction action;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public ActionInvoker(int start, int end, int batchSize, [In][IsReadOnly] ref TAction action)
			{
				this.start = 0;
				this.end = 0;
				this.batchSize = 0;
				this.action = default(TAction);
			}

			public void Invoke(int i)
			{
			}
		}

		[IsReadOnly]
		private struct Action2DInvoker<TAction> where TAction : struct, IAction2D
		{
			private readonly int startY;

			private readonly int endY;

			private readonly int startX;

			private readonly int endX;

			private readonly int batchHeight;

			private readonly TAction action;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public Action2DInvoker(int startY, int endY, int startX, int endX, int batchHeight, [In][IsReadOnly] ref TAction action)
			{
				this.startY = 0;
				this.endY = 0;
				this.startX = 0;
				this.endX = 0;
				this.batchHeight = 0;
				this.action = default(TAction);
			}

			public void Invoke(int i)
			{
			}
		}

		[IsReadOnly]
		private struct InActionInvoker<TItem, TAction> where TAction : struct, IInAction<TItem>
		{
			private readonly int batchSize;

			[Nullable(new byte[] { 0, 1 })]
			private readonly ReadOnlyMemory<TItem> memory;

			private readonly TAction action;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public InActionInvoker(int batchSize, [Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<TItem> memory, [In][IsReadOnly] ref TAction action)
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				this.batchSize = 0;
				this.memory = default(ReadOnlyMemory<TItem>);
				this.action = default(TAction);
			}

			public void Invoke(int i)
			{
			}
		}

		[IsReadOnly]
		private struct InActionInvokerWithReadOnlyMemory2D<TItem, TAction> where TAction : struct, IInAction<TItem>
		{
			private readonly int batchHeight;

			[Nullable(new byte[] { 0, 1 })]
			private readonly ReadOnlyMemory2D<TItem> memory;

			private readonly TAction action;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public InActionInvokerWithReadOnlyMemory2D(int batchHeight, [Nullable(new byte[] { 0, 1 })] ReadOnlyMemory2D<TItem> memory, [In][IsReadOnly] ref TAction action)
			{
				this.batchHeight = 0;
				this.memory = default(ReadOnlyMemory2D<TItem>);
				this.action = default(TAction);
			}

			public void Invoke(int i)
			{
			}
		}

		[IsReadOnly]
		private struct RefActionInvoker<TItem, TAction> where TAction : struct, IRefAction<TItem>
		{
			private readonly int batchSize;

			[Nullable(new byte[] { 0, 1 })]
			private readonly ReadOnlyMemory<TItem> memory;

			private readonly TAction action;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public RefActionInvoker(int batchSize, [Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<TItem> memory, [In][IsReadOnly] ref TAction action)
			{
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				this.batchSize = 0;
				this.memory = default(ReadOnlyMemory<TItem>);
				this.action = default(TAction);
			}

			public void Invoke(int i)
			{
			}
		}

		[IsReadOnly]
		private struct RefActionInvokerWithReadOnlyMemory2D<TItem, TAction> where TAction : struct, IRefAction<TItem>
		{
			private readonly int batchHeight;

			[Nullable(new byte[] { 0, 1 })]
			private readonly Memory2D<TItem> memory;

			private readonly TAction action;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public RefActionInvokerWithReadOnlyMemory2D(int batchHeight, [Nullable(new byte[] { 0, 1 })] Memory2D<TItem> memory, [In][IsReadOnly] ref TAction action)
			{
				this.batchHeight = 0;
				this.memory = default(Memory2D<TItem>);
				this.action = default(TAction);
			}

			public void Invoke(int i)
			{
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For<TAction>(Range range) where TAction : struct, IAction
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For<TAction>(Range range, int minimumActionsPerThread) where TAction : struct, IAction
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For<TAction>(Range range, [In][IsReadOnly] ref TAction action) where TAction : struct, IAction
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For<TAction>(Range range, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IAction
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For<TAction>(int start, int end) where TAction : struct, IAction
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For<TAction>(int start, int end, int minimumActionsPerThread) where TAction : struct, IAction
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For<TAction>(int start, int end, [In][IsReadOnly] ref TAction action) where TAction : struct, IAction
		{
		}

		public static void For<TAction>(int start, int end, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IAction
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Range i, Range j) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Range i, Range j, int minimumActionsPerThread) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Range i, Range j, [In][IsReadOnly] ref TAction action) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Range i, Range j, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Rectangle area) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Rectangle area, int minimumActionsPerThread) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Rectangle area, [In][IsReadOnly] ref TAction action) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(Rectangle area, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(int top, int bottom, int left, int right) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(int top, int bottom, int left, int right, int minimumActionsPerThread) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void For2D<TAction>(int top, int bottom, int left, int right, [In][IsReadOnly] ref TAction action) where TAction : struct, IAction2D
		{
		}

		public static void For2D<TAction>(int top, int bottom, int left, int right, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IAction2D
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<TItem> memory) where TAction : struct, IInAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<TItem> memory, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<TItem> memory, [In][IsReadOnly] ref TAction action) where TAction : struct, IInAction<TItem>
		{
		}

		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory<TItem> memory, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory2D<TItem> memory) where TAction : struct, IInAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory2D<TItem> memory, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory2D<TItem> memory, [In][IsReadOnly] ref TAction action) where TAction : struct, IInAction<TItem>
		{
		}

		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] ReadOnlyMemory2D<TItem> memory, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory<TItem> memory) where TAction : struct, IRefAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory<TItem> memory, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory<TItem> memory, [In][IsReadOnly] ref TAction action) where TAction : struct, IRefAction<TItem>
		{
		}

		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory<TItem> memory, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory2D<TItem> memory) where TAction : struct, IRefAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory2D<TItem> memory, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory2D<TItem> memory, [In][IsReadOnly] ref TAction action) where TAction : struct, IRefAction<TItem>
		{
		}

		public static void ForEach<TItem, TAction>([Nullable(new byte[] { 0, 1 })] Memory2D<TItem> memory, [In][IsReadOnly] ref TAction action, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForInvalidMinimumActionsPerThread()
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForStartGreaterThanEnd()
		{
		}

		[NullableContext(1)]
		private static void ThrowArgumentExceptionForRangeIndexFromEnd(string name)
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForTopGreaterThanBottom()
		{
		}

		private static void ThrowArgumentOutOfRangeExceptionForLeftGreaterThanRight()
		{
		}
	}
}
