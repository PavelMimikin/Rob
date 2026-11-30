using UnityEngine;

namespace Game.Battle.Arrest
{
	[CreateAssetMenu(fileName = "PlayerSurrenderArrestViewDescription", menuName = "ScriptableObjects/ViewDescription/PlayerSurrenderArrestViewDescription", order = 0)]
	public class PlayerSurrenderArrestViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public double SurrenderTimeMilliseconds { get; private set; }

		[field: SerializeField]
		public float SurrenderAnimationDistance { get; private set; }
	}
}
