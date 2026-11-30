using Models.Models.SkeletonAnimation;
using Models.References.Character;

namespace Models.HitBox.SkeletonAnimationState
{
	public interface ISkeletonAnimationState
	{
		void Calculate(SkeletonAnimationModel skeletonAnimationModel, out BlendTreeDescription blendTree);
	}
}
