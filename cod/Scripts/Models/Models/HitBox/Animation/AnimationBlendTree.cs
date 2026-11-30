using System.Runtime.CompilerServices;
using Models.HitBox.Arg;
using Models.HitBox.BlendTreeNode;
using Models.HitBox.MotionTime;

namespace Models.HitBox.Animation
{
	public class AnimationBlendTree
	{
		[CompilerGenerated]
		private readonly IBlendTreeNode _003CNode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlendTreeMotionTime _003CMotionTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlendTreeArg[] _003CArgs_003Ek__BackingField;

		public IBlendTreeNode Node
		{
			[CompilerGenerated]
			get
			{
				return _003CNode_003Ek__BackingField;
			}
		}

		public BlendTreeMotionTime MotionTime
		{
			[CompilerGenerated]
			get
			{
				return _003CMotionTime_003Ek__BackingField;
			}
		}

		public BlendTreeArg[] Args
		{
			[CompilerGenerated]
			get
			{
				return _003CArgs_003Ek__BackingField;
			}
		}

		public AnimationBlendTree(IBlendTreeNode node, BlendTreeMotionTime motionTime, BlendTreeArg[] args)
		{
		}
	}
}
