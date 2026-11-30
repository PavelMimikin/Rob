using System.Collections.Generic;

namespace Models.Utils.Collections.PriorityCollections.Data
{
	public class PriorityQueueData<T>
	{
		public IComparer<T> Comparer;

		public int Capacity;

		public int Size;

		public T[] Items;
	}
}
