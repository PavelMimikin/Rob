using System.Collections.Generic;

namespace Models.Utils.LinkedQueue
{
	public interface ILinkedQueue<T>
	{
		int Count { get; }

		IEnumerable<T> Models { get; }

		bool Contains(T model);

		void Remove(T model);

		void Add(T model);

		T ClosestEnd();

		bool IsEmpty();

		void Clear();
	}
}
