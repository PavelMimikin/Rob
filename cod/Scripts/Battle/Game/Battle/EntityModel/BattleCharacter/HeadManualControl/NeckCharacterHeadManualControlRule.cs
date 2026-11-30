using Models.Models.SkeletonAnimation;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl
{
	public class NeckCharacterHeadManualControlRule : CharacterHeadManualControlRule
	{
		private readonly SkeletonAnimationModel _skeletonAnimationModel;

		public NeckCharacterHeadManualControlRule(SkeletonAnimationModel skeletonAnimationModel)
		{
		}

		public override void Update(Transform boneTransform, Quaternion constraintRotation, Quaternion lookRotation, float weight)
		{
		}
	}
}
