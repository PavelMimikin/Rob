using System;
using UnityEngine.Pool;

namespace Core.Pool
{
	public abstract class UpdaterPoolItem
	{
		private ObjectPool<object> _updaterPool;

		private Action _poolDispose;

		protected abstract void Dispose();

		internal Action GetDisposeAction(ObjectPool<object> updaterPool)
		{
			return null;
		}

		public void Update()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		private void PoolDispose()
		{
		}
	}
}
