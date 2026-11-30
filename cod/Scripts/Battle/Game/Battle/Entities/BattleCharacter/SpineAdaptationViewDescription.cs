using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter
{
	[CreateAssetMenu(fileName = "SpineAdaptation", menuName = "ScriptableObjects/IK/SpineAdaptation", order = 0)]
	public class SpineAdaptationViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public Quaternion MeleeHitMan { get; private set; }

		[field: SerializeField]
		public Quaternion GrenadeThrowMan { get; private set; }

		[field: SerializeField]
		public Quaternion GrenadeThrowCrouchMan { get; private set; }

		[field: SerializeField]
		public Quaternion MeleeHitWoman { get; private set; }

		[field: SerializeField]
		public Quaternion GrenadeThrowWoman { get; private set; }

		[field: SerializeField]
		public Quaternion GrenadeThrowCrouchWoman { get; private set; }
	}
}
