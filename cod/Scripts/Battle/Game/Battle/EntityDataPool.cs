using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace Game.Battle
{
	public class EntityDataPool<T> where T : class
	{
		private readonly ObjectPool<T> _pool;

		private readonly Dictionary<int, T> _entities;

		public EntityDataPool(Func<T> build)
		{
		}

		public T Get(int entityId)
		{
			return null;
		}

		public void Release(int entityId)
		{
		}
	}
}
