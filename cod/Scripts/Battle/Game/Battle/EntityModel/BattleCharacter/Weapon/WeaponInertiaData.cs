using System;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	[Serializable]
	public class WeaponInertiaData
	{
		[field: SerializeField]
		public Vector3 PositionWeight { get; private set; }

		[field: SerializeField]
		public Vector3 RotationWeight { get; private set; }

		[field: SerializeField]
		public float LerpSpeed { get; private set; }

		[field: SerializeField]
		public Transform Pivot { get; private set; }
	}
}
