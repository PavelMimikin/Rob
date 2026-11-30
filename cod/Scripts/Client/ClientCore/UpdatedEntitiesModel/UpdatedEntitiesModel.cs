using System.Collections.Generic;

namespace ClientCore.UpdatedEntitiesModel
{
	public class UpdatedEntitiesModel : IUpdatedEntitiesModel
	{
		private readonly HashSet<int> _added;

		private readonly HashSet<int> _removed;

		public HashSet<int> Added
		{
			get
			{
				return null;
			}
		}

		public HashSet<int> Removed
		{
			get
			{
				return null;
			}
		}

		public void Add(int id)
		{
		}

		public void Remove(int id)
		{
		}

		public void Clear()
		{
		}
	}
}
