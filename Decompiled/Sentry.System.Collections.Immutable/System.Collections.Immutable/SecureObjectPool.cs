namespace System.Collections.Immutable;

internal class SecureObjectPool
{
	private static int s_poolUserIdCounter;

	internal const int UnassignedId = -1;

	internal static int NewId()
	{
		return 0;
	}
}
internal class SecureObjectPool<T, TCaller> where T : notnull where TCaller : notnull, ISecurePooledObjectUser
{
	public void TryAdd(TCaller caller, SecurePooledObject<T> item)
	{
	}

	public bool TryTake(TCaller caller, out SecurePooledObject<T>? item)
	{
		item = null;
		return false;
	}

	public SecurePooledObject<T> PrepNew(TCaller caller, T newValue)
	{
		return null;
	}
}
