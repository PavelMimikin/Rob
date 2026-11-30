using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	internal struct BitStack
	{
		private const int AllocationFreeMaxDepth = 64;

		private const int DefaultInitialArraySize = 2;

		private int[] _array;

		private ulong _allocationFreeContainer;

		private int _currentDepth;

		public int CurrentDepth
		{
			get
			{
				return 0;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void PushTrue()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void PushFalse()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void PushToArray(bool value)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Pop()
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool PopFromArray()
		{
			return false;
		}

		private void DoubleArray(int minSize)
		{
		}

		public void SetFirstBit()
		{
		}

		public void ResetFirstBit()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int Div32Rem(int number, out int remainder)
		{
			remainder = default(int);
			return 0;
		}
	}
}
