using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Entities.Player.Recoil
{
	[CreateAssetMenu(fileName = "Recoil", menuName = "ScriptableObjects/SpriteRecoil")]
	public class SpriteRecoilViewDescription : ScriptableObject
	{
		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float BoundY { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float ThresholdY { get; private set; }

		[field: SerializeField]
		public float CumulativeRandomScale { get; private set; }

		[field: SerializeField]
		public float BulletRandomScale { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 0.2f)]
		public float AttackDuration { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 2f)]
		public float DecayStartDelay { get; private set; }

		[field: SerializeField]
		[field: Range(1f, 20f)]
		public float DecayEasingSpeed { get; private set; }

		[field: SerializeField]
		public List<Vector2> Offsets { get; private set; }
	}
}
