using System;
using System.Collections.Generic;

namespace Models.Utils.Pool
{
	public class Pool<T> : IPool<T>
	{
		private readonly Func<T> _build;

		private readonly Queue<T> _items;

		public Pool(Func<T> build, int startCount)
		{
		}

		public T Get()
		{
			return default(T);
		}

		public void Release(T item)
		{
		}
	}
}
