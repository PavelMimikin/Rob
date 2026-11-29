using System;
using System.Collections.Generic;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode;

public interface IBlendTreeNode
{
	void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, List<(AnimationClip AnimationClip, float Weight)> result);
}
