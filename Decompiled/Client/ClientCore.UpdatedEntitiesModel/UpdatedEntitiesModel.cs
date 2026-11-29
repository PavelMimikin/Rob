using System.Collections.Generic;

namespace ClientCore.UpdatedEntitiesModel;

public class UpdatedEntitiesModel : IUpdatedEntitiesModel
{
	private readonly HashSet<int> _added;

	private readonly HashSet<int> _removed;

	public HashSet<int> Added => null;

	public HashSet<int> Removed => null;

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
