using IK;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class HeadAdaptationManualBehavior : ManualBehaviour
	{
		[SerializeField]
		private Transform _root;

		[SerializeField]
		private Transform _boneTarget;

		private Quaternion _edgeOverrideRotation;

		public float AnimationWeight { get; set; }

		public void SetOverrideRotation(Quaternion edgeOverrideRotation)
		{
		}

		public override void ManualUpdate()
		{
		}
	}
}
