using IK;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class DroppedItemAnimationHelperManualBehavior : ManualBehaviour
	{
		[SerializeField]
		private Transform _root;

		[SerializeField]
		private Transform _item;

		[Range(0f, 1f)]
		public float Weight;

		public Vector3 Position;

		public Quaternion Rotation;

		public override void ManualUpdate()
		{
		}
	}
}
