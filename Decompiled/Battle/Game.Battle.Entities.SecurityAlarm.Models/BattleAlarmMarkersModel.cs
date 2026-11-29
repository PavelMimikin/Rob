using System.Collections.Generic;
using Framework.Core.Collections;
using UnityEngine;

namespace Game.Battle.Entities.SecurityAlarm.Models;

public class BattleAlarmMarkersModel
{
	private readonly Dictionary<int, (Vector3 position, long startTs, long endTs)> _alarmsByEntityId;

	private readonly HashSet<Vector3> _dirtyPositions;

	public ReadOnly.Dictionary<int, (Vector3 position, long startTs, long endTs)> AlarmsByEntityId { get; }

	public ReadOnly.HashSet<Vector3> DirtyPositions { get; }

	public void ClearDirty()
	{
	}

	public void AddByEntity(int entityId, Vector3 position, long startTs, long endTs)
	{
	}

	public void RemoveByEntity(int entityId)
	{
	}
}
