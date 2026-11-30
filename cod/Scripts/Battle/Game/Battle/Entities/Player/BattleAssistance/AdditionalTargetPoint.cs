using System;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	[Serializable]
	public class AdditionalTargetPoint
	{
		[field: SerializeField]
		public Transform Transform { get; private set; }

		[field: SerializeField]
		public TargetPointRange Range { get; private set; }
	}
}
