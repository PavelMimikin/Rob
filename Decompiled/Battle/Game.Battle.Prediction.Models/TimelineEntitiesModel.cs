using System.Collections.Generic;
using System.Numerics;
using Game.Battle.Prediction.Data;

namespace Game.Battle.Prediction.Models;

public class TimelineEntitiesModel
{
	private int _entitiesCount;

	private TimelineEntityData[] _entities;

	private readonly Dictionary<int, int> _entityIdToIndex;

	public int Count => 0;

	public TimelineEntitiesModel(int capacity = 16)
	{
	}

	public ref TimelineEntityData Get(int index)
	{
		throw null;
	}

	public bool TryGetEntityIndex(int entityId, out int index)
	{
		index = default;
		return false;
	}

	public void Add(int entityId, float maxSpeed, float radius, in Vector3 position, TimelineTimeOffsetTargetModel timeOffsetTarget, TimelineTimeOffsetModel timeOffset, long latestSnapshotStateTs)
	{
	}

	public void Clear()
	{
	}
}
