using Models.Models.SkeletonAnimation;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl
{
	public class HeadCharacterHeadManualControlRule : CharacterHeadManualControlRule
	{
		private readonly SkeletonAnimationModel _skeletonAnimationModel;

		public HeadCharacterHeadManualControlRule(SkeletonAnimationModel skeletonAnimationModel)
		{
		}

		public override void Update(Transform boneTransform, Quaternion constraintRotation, Quaternion lookRotation, float weight)
		{
		}
	}
}
