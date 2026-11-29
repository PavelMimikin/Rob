using System.Collections.Generic;
using Models.Utils.LinkedQueue;

namespace Models.Models.SubscribeEntities;

public class SubscribeEntitiesModel
{
	public const int Limit = 4;

	private readonly ILinkedQueue<int> _ids;

	public int Count => 0;

	public int First => 0;

	public IEnumerable<int> Entities => null;

	public HashSet<int> Added { get; }

	public HashSet<int> Removed { get; }

	public bool Contains(int entityId)
	{
		return false;
	}

	public void Add(int entityId)
	{
	}

	public void Remove(int entityId)
	{
	}

	public void Clear()
	{
	}
}
