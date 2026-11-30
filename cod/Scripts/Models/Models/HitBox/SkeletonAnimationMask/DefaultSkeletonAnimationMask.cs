using Models.References.Character;

namespace Models.HitBox.SkeletonAnimationMask
{
	public class DefaultSkeletonAnimationMask : ISkeletonAnimationMask
	{
		private readonly BlendTreeDescription _blendTree;

		private readonly byte _mask;

		public DefaultSkeletonAnimationMask(BlendTreeDescription blendTree, byte mask)
		{
		}

		public void Calculate(out BlendTreeDescription blendTree, out byte mask)
		{
			blendTree = null;
			mask = default(byte);
		}
	}
}
