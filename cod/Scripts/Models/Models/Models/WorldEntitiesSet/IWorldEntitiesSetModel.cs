using System.Collections;
using System.Collections.Generic;

namespace Models.Models.WorldEntitiesSet
{
	public interface IWorldEntitiesSetModel : IEnumerable<int>, IEnumerable
	{
		bool Contains(int id);
	}
}
