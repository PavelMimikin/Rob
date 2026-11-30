using UnityEngine;

namespace Content.PoolCallbackReceiver
{
	public class PoolHideCallbackReceiver : IPoolCallbackReceiver
	{
		public static readonly PoolHideCallbackReceiver Instance;

		private PoolHideCallbackReceiver()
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
