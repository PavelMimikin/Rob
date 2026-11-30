using System.Collections.Generic;

namespace Models.Utils.Collections.PriorityCollections.Data
{
	public class PrioritySetData<T>
	{
		public IComparer<T> Comparer;

		public int Capacity;

		public int Size;

		public T[] Items;

		public readonly Dictionary<T, int> ItemToIndex;
	}
}
