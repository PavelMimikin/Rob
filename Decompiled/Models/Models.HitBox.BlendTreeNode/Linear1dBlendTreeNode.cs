using System;
using System.Collections.Generic;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode;

public class Linear1dBlendTreeNode : IBlendTreeNode
{
	public IBlendTreeNode[] Nodes { get; }

	public float[] Weights { get; }

	public int Arg0 { get; }

	public float Arg0MinValue { get; }

	public float Arg0MaxValue { get; }

	public float[] IntervalInvLengths { get; }

	public Linear1dBlendTreeNode(IBlendTreeNode[] nodes, float[] weights, int arg0, float arg0MinValue, float arg0MaxValue, float[] intervalInvLengths)
	{
	}

	public void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, List<(AnimationClip AnimationClip, float Weight)> result)
	{
	}
}
