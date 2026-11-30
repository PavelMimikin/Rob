using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using UnityEngine;

namespace Game.Battle.Entities.SecurityAlarm.Models
{
	public class BattleAlarmMarkersModel
	{
		[TupleElementNames(new string[] { "position", "startTs", "endTs" })]
		private readonly Dictionary<int, ValueTuple<Vector3, long, long>> _alarmsByEntityId;

		private readonly HashSet<Vector3> _dirtyPositions;

		[TupleElementNames(new string[] { "position", "startTs", "endTs" })]
		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, ValueTuple<Vector3, long, long>> _003CAlarmsByEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.HashSet<Vector3> _003CDirtyPositions_003Ek__BackingField;

		[TupleElementNames(new string[] { "position", "startTs", "endTs" })]
		public ReadOnly.Dictionary<int, ValueTuple<Vector3, long, long>> AlarmsByEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmsByEntityId_003Ek__BackingField;
			}
		}

		public ReadOnly.HashSet<Vector3> DirtyPositions
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyPositions_003Ek__BackingField;
			}
		}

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
}
