using UnityEngine;

namespace Content.PoolCallbackReceiver
{
	public class PoolEmptyCallbackReceiver : IPoolCallbackReceiver
	{
		public static readonly PoolEmptyCallbackReceiver Instance;

		private PoolEmptyCallbackReceiver()
		{
		}

		public void OnPut(GameObject content)
		{
		}

		public void OnTake(GameObject content)
		{
		}
	}
}
