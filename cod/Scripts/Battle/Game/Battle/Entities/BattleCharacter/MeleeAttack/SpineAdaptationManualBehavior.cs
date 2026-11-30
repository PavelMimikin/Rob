using IK;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.MeleeAttack
{
	public class SpineAdaptationManualBehavior : ManualBehaviour
	{
		[SerializeField]
		private Transform _root;

		[SerializeField]
		private Transform _boneTarget;

		[SerializeField]
		private Transform _boneEdge;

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
