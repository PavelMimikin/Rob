using UnityEngine;

namespace Game.Battle
{
	[CreateAssetMenu(fileName = "CopSurrenderViewDescription", menuName = "ScriptableObjects/ViewDescription/CopSurrenderViewDescription")]
	public class CopSurrenderViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public float CopScreamDistance { get; private set; }

		[field: SerializeField]
		public float MinOffsetBorder { get; private set; }

		[field: SerializeField]
		public float MaxOffsetBorder { get; private set; }

		[field: SerializeField]
		public float MinOffsetFactor { get; private set; }

		[field: SerializeField]
		public float MaxOffsetFactor { get; private set; }
	}
}
