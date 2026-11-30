using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;

namespace CommunityToolkit.HighPerformance
{
	public static class SpinLockExtensions
	{
		[IsByRefLike]
		[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
		[IsReadOnly]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public struct UnsafeLock
		{
			private unsafe readonly SpinLock* spinLock;

			private readonly bool lockTaken;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal unsafe UnsafeLock(SpinLock* spinLock)
			{
				this.spinLock = null;
				lockTaken = false;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void Dispose()
			{
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Obsolete("Use SpinLockExtensions.Enter(ref SpinLock) instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public unsafe static UnsafeLock Enter(SpinLock* spinLock)
		{
			return default(UnsafeLock);
		}
	}
}
