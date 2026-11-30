using System;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace Core.Pool
{
	public class UpdaterPool
	{
		private readonly Dictionary<Type, ObjectPool<object>> _poolCollection;

		public T Get<T>(IRegisterDisposable disposable) where T : UpdaterPoolItem, new()
		{
			return null;
		}
	}
}
