using System;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	[Serializable]
	public class RecoilAnimationData
	{
		[field: SerializeField]
		public float Amplitude { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float Force { get; private set; }

		[field: SerializeField]
		public float Give { get; private set; }
	}
}
