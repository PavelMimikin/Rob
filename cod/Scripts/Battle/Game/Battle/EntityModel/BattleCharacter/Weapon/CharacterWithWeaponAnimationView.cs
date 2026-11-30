using IK;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	public class CharacterWithWeaponAnimationView : MonoBehaviour
	{
		[SerializeField]
		public ManualBehaviourOrder _order;

		[field: SerializeField]
		public DistancesIKView Distances { get; private set; }

		[field: SerializeField]
		public PoseIKView ArmedPose { get; private set; }

		[field: SerializeField]
		public PoseIKView LeftElbowPose { get; private set; }

		[field: SerializeField]
		public PoseIKView LeftWristsPose { get; private set; }

		[field: SerializeField]
		public PoseIKView RightWristPose { get; private set; }

		[field: SerializeField]
		public ForearmStraightenerView LeftForearmStraightener { get; private set; }

		[field: SerializeField]
		public LimbIKView LeftHandIK { get; private set; }

		[field: SerializeField]
		public LimbIKView RightHandIK { get; private set; }

		[field: SerializeField]
		public LimbIKView LeftFootIK { get; private set; }

		[field: SerializeField]
		public LimbIKView RightFootIK { get; private set; }

		[field: SerializeField]
		public LimbIKView NeckIKView { get; private set; }

		[field: SerializeField]
		public AnimationIKView ShotAnimationIK { get; private set; }

		[field: SerializeField]
		public CharacterWeaponMagazineView MagazineView { get; private set; }

		[field: SerializeField]
		public DiscardTransformView DiscardTransformView { get; private set; }

		[field: SerializeField]
		public Renderer MockRenderer { get; private set; }

		[field: SerializeField]
		public Transform PhantomRightHand { get; private set; }

		[field: SerializeField]
		public Transform PhantomLeftElbow { get; private set; }

		[field: SerializeField]
		public Transform PhantomRightElbow { get; private set; }

		[field: SerializeField]
		public AnimationIKView IdleWeaponAnimation { get; private set; }

		[field: SerializeField]
		public AnimatorIKWeightManager IkWeightManager { get; private set; }

		public void ManualUpdate()
		{
		}

		private void OverrideIKWeights()
		{
		}

		private void OverrideWeightedIK(IWeightedImpact weightedIk, TargetIK target)
		{
		}

		public void SetDeath()
		{
		}
	}
}
