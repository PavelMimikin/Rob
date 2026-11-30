using Models.References.Character;

namespace Models.HitBox.SkeletonAnimationMask
{
	public class EmptySkeletonAnimationMask : ISkeletonAnimationMask
	{
		public void Calculate(out BlendTreeDescription blendTree, out byte mask)
		{
			blendTree = null;
			mask = default(byte);
		}
	}
}
