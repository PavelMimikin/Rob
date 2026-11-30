using UnityEngine.ResourceManagement.AsyncOperations;

namespace UnityEngine.Localization
{
	internal static class AsyncOperationUtility
	{
		public static T SynchronousLoad<T>(AsyncOperationHandle<T> op)
		{
			return default(T);
		}
	}
}
