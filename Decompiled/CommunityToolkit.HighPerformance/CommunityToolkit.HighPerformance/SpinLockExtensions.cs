using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;

namespace CommunityToolkit.HighPerformance;

public static class SpinLockExtensions
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public readonly ref struct UnsafeLock
	{
		private unsafe readonly SpinLock* spinLock = null;

		private readonly bool lockTaken = false;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal unsafe UnsafeLock(SpinLock* spinLock)
		{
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
		return default;
	}
}
