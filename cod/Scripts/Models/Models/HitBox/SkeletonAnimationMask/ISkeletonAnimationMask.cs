using Models.References.Character;

namespace Models.HitBox.SkeletonAnimationMask
{
	public interface ISkeletonAnimationMask
	{
		void Calculate(out BlendTreeDescription blendTree, out byte mask);
	}
}
