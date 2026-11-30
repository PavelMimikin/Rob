using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	internal class SecureObjectPool
	{
		private static int s_poolUserIdCounter;

		internal const int UnassignedId = -1;

		internal static int NewId()
		{
			return 0;
		}
	}
	[NullableContext(1)]
	[Nullable(0)]
	internal class SecureObjectPool<T, TCaller> where TCaller : ISecurePooledObjectUser
	{
		public void TryAdd(TCaller caller, SecurePooledObject<T> item)
		{
		}

		public bool TryTake(TCaller caller, [Nullable(new byte[] { 2, 1 })] out SecurePooledObject<T> item)
		{
			item = null;
			return false;
		}

		public SecurePooledObject<T> PrepNew(TCaller caller, T newValue)
		{
			return null;
		}
	}
}
