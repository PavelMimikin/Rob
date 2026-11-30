namespace System.Collections.Generic
{
	internal static class EnumerableHelpers
	{
		internal static void Reset<T>(ref T enumerator) where T : IEnumerator
		{
		}

		internal static IEnumerator<T> GetEmptyEnumerator<T>()
		{
			return null;
		}
	}
}
