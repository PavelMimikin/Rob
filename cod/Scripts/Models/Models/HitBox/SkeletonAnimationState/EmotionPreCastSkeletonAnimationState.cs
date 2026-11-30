using Models.Models.SkeletonAnimation;
using Models.References.Character;

namespace Models.HitBox.SkeletonAnimationState
{
	public class EmotionPreCastSkeletonAnimationState : ISkeletonAnimationState
	{
		private readonly BlendTreeDescription _blendTree;

		public void Calculate(SkeletonAnimationModel skeletonAnimationModel, out BlendTreeDescription blendTree)
		{
			blendTree = null;
		}
	}
}
