using System.Runtime.CompilerServices;

namespace System.Text.Json
{
	internal struct BitStack
	{
		private int[] _array;

		private ulong _allocationFreeContainer;

		private int _currentDepth;

		public int CurrentDepth
		{
			[IsReadOnly]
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
		[IsReadOnly]
		private bool PeekInArray()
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
