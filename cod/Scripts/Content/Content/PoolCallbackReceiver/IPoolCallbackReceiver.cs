using UnityEngine;

namespace Content.PoolCallbackReceiver
{
	public interface IPoolCallbackReceiver
	{
		void OnPut(GameObject content);

		void OnTake(GameObject content);
	}
}
