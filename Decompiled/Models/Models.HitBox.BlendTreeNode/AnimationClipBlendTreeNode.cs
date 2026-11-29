using System;
using System.Collections.Generic;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode;

public class AnimationClipBlendTreeNode : IBlendTreeNode
{
	public AnimationClip AnimationClip { get; }

	public AnimationClipBlendTreeNode(AnimationClip animationClip)
	{
	}

	public void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, List<(AnimationClip AnimationClip, float Weight)> result)
	{
	}
}
