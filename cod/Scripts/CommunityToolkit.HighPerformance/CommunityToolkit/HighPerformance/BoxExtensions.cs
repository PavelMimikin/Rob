using System.Runtime.CompilerServices;

namespace CommunityToolkit.HighPerformance
{
	public static class BoxExtensions
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ref T GetReference<T>([Nullable(new byte[] { 1, 0 })] this Box<T> box) where T : struct
		{
			throw null;
		}
	}
}
