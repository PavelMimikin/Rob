using UnityEngine;

namespace Game.Battle
{
	[CreateAssetMenu(fileName = "ParticleRecyclerDescription", menuName = "ScriptableObjects/ViewDescription/ParticleRecyclerDescription", order = 99)]
	public class ParticleRecyclerDescription : ScriptableObject
	{
		[field: SerializeField]
		public int Amount { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float MinProbability { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float MaxProbability { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float MinProbabilityPlayer { get; private set; }

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float MaxProbabilityPlayer { get; private set; }

		[field: Header("Player hit vfx simplification")]
		[field: Tooltip("Попадания игрока считаются кучными, если новое попадание ближе этого расстояния к предыдущему. В кучной серии эффекты чередуются: полный, упрощённый, полный...")]
		[field: SerializeField]
		[field: Min(0f)]
		public float PlayerHitClusterDistance { get; private set; }

		[field: Tooltip("Максимальная пауза между попаданиями игрока, при которой серия ещё считается непрерывной, сек.")]
		[field: SerializeField]
		[field: Min(0f)]
		public float PlayerHitClusterDuration { get; private set; }
	}
}
