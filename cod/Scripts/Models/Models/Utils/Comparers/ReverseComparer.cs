using System.Collections.Generic;

namespace Models.Utils.Comparers
{
	public class ReverseComparer<T> : IComparer<T>
	{
		private readonly IComparer<T> _comparer;

		public ReverseComparer(IComparer<T> comparer)
		{
		}

		public int Compare(T x, T y)
		{
			return 0;
		}
	}
}
