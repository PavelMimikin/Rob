using Models.HitBox.Arg;
using Models.HitBox.BlendTreeNode;
using Models.HitBox.MotionTime;

namespace Models.HitBox.Animation;

public class AnimationBlendTree
{
	public IBlendTreeNode Node { get; }

	public BlendTreeMotionTime MotionTime { get; }

	public BlendTreeArg[] Args { get; }

	public AnimationBlendTree(IBlendTreeNode node, BlendTreeMotionTime motionTime, BlendTreeArg[] args)
	{
	}
}
