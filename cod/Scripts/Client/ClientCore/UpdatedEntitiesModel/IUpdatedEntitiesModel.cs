using System.Collections.Generic;

namespace ClientCore.UpdatedEntitiesModel
{
	public interface IUpdatedEntitiesModel
	{
		HashSet<int> Added { get; }

		HashSet<int> Removed { get; }

		void Add(int id);

		void Remove(int id);

		void Clear();
	}
}
