using System;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance.Helpers;

public static class ParallelHelper
{
	private readonly struct ActionInvoker<TAction>(int start, int end, int batchSize, in TAction action) where TAction : struct, IAction
	{
		private readonly int start = 0;

		private readonly int end = 0;

		private readonly int batchSize = 0;

		private readonly TAction action = default;

		public void Invoke(int i)
		{
		}
	}

	private readonly struct Action2DInvoker<TAction>(int startY, int endY, int startX, int endX, int batchHeight, in TAction action) where TAction : struct, IAction2D
	{
		private readonly int startY = 0;

		private readonly int endY = 0;

		private readonly int startX = 0;

		private readonly int endX = 0;

		private readonly int batchHeight = 0;

		private readonly TAction action = default;

		public void Invoke(int i)
		{
		}
	}

	private readonly struct InActionInvoker<TItem, TAction>(int batchSize, ReadOnlyMemory<TItem> memory, in TAction action) where TAction : struct, IInAction<TItem>
	{
		private readonly int batchSize = 0;

		private readonly ReadOnlyMemory<TItem> memory = default;

		private readonly TAction action = default;

		public void Invoke(int i)
		{
		}
	}

	private readonly struct InActionInvokerWithReadOnlyMemory2D<TItem, TAction>(int batchHeight, ReadOnlyMemory2D<TItem> memory, in TAction action) where TAction : struct, IInAction<TItem>
	{
		private readonly int batchHeight = 0;

		private readonly ReadOnlyMemory2D<TItem> memory = default;

		private readonly TAction action = default;

		public void Invoke(int i)
		{
		}
	}

	private readonly struct RefActionInvoker<TItem, TAction>(int batchSize, ReadOnlyMemory<TItem> memory, in TAction action) where TAction : struct, IRefAction<TItem>
	{
		private readonly int batchSize = 0;

		private readonly ReadOnlyMemory<TItem> memory = default;

		private readonly TAction action = default;

		public void Invoke(int i)
		{
		}
	}

	private readonly struct RefActionInvokerWithReadOnlyMemory2D<TItem, TAction>(int batchHeight, Memory2D<TItem> memory, in TAction action) where TAction : struct, IRefAction<TItem>
	{
		private readonly int batchHeight = 0;

		private readonly Memory2D<TItem> memory = default;

		private readonly TAction action = default;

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
	public static void For<TAction>(Range range, in TAction action) where TAction : struct, IAction
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void For<TAction>(Range range, in TAction action, int minimumActionsPerThread) where TAction : struct, IAction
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
	public static void For<TAction>(int start, int end, in TAction action) where TAction : struct, IAction
	{
	}

	public static void For<TAction>(int start, int end, in TAction action, int minimumActionsPerThread) where TAction : struct, IAction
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
	public static void For2D<TAction>(Range i, Range j, in TAction action) where TAction : struct, IAction2D
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void For2D<TAction>(Range i, Range j, in TAction action, int minimumActionsPerThread) where TAction : struct, IAction2D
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
	public static void For2D<TAction>(Rectangle area, in TAction action) where TAction : struct, IAction2D
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void For2D<TAction>(Rectangle area, in TAction action, int minimumActionsPerThread) where TAction : struct, IAction2D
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
	public static void For2D<TAction>(int top, int bottom, int left, int right, in TAction action) where TAction : struct, IAction2D
	{
	}

	public static void For2D<TAction>(int top, int bottom, int left, int right, in TAction action, int minimumActionsPerThread) where TAction : struct, IAction2D
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(ReadOnlyMemory<TItem> memory) where TAction : struct, IInAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(ReadOnlyMemory<TItem> memory, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(ReadOnlyMemory<TItem> memory, in TAction action) where TAction : struct, IInAction<TItem>
	{
	}

	public static void ForEach<TItem, TAction>(ReadOnlyMemory<TItem> memory, in TAction action, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(ReadOnlyMemory2D<TItem> memory) where TAction : struct, IInAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(ReadOnlyMemory2D<TItem> memory, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(ReadOnlyMemory2D<TItem> memory, in TAction action) where TAction : struct, IInAction<TItem>
	{
	}

	public static void ForEach<TItem, TAction>(ReadOnlyMemory2D<TItem> memory, in TAction action, int minimumActionsPerThread) where TAction : struct, IInAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(Memory<TItem> memory) where TAction : struct, IRefAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(Memory<TItem> memory, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(Memory<TItem> memory, in TAction action) where TAction : struct, IRefAction<TItem>
	{
	}

	public static void ForEach<TItem, TAction>(Memory<TItem> memory, in TAction action, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(Memory2D<TItem> memory) where TAction : struct, IRefAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(Memory2D<TItem> memory, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ForEach<TItem, TAction>(Memory2D<TItem> memory, in TAction action) where TAction : struct, IRefAction<TItem>
	{
	}

	public static void ForEach<TItem, TAction>(Memory2D<TItem> memory, in TAction action, int minimumActionsPerThread) where TAction : struct, IRefAction<TItem>
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForInvalidMinimumActionsPerThread()
	{
	}

	private static void ThrowArgumentOutOfRangeExceptionForStartGreaterThanEnd()
	{
	}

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
