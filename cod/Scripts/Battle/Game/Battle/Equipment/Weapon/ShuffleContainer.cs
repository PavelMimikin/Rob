using System.Collections.Generic;

namespace Game.Battle.Equipment.Weapon
{
	public class ShuffleContainer<T>
	{
		private List<T> _collection;

		private int _iterator;

		public ShuffleContainer(IEnumerable<T> collection)
		{
		}

		public ShuffleContainer()
		{
		}

		public T GetNext()
		{
			return default(T);
		}

		public void SetCollection(IEnumerable<T> collection)
		{
		}
	}
}
