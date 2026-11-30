using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode
{
	public class AnimationClipBlendTreeNode : IBlendTreeNode
	{
		[CompilerGenerated]
		private readonly AnimationClip _003CAnimationClip_003Ek__BackingField;

		public AnimationClip AnimationClip
		{
			[CompilerGenerated]
			get
			{
				return _003CAnimationClip_003Ek__BackingField;
			}
		}

		public AnimationClipBlendTreeNode(AnimationClip animationClip)
		{
		}

		public void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, [TupleElementNames(new string[] { "AnimationClip", "Weight" })] List<ValueTuple<AnimationClip, float>> result)
		{
		}
	}
}
