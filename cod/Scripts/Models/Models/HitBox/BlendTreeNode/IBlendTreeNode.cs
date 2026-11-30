using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode
{
	public interface IBlendTreeNode
	{
		void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, [TupleElementNames(new string[] { "AnimationClip", "Weight" })] List<ValueTuple<AnimationClip, float>> result);
	}
}
