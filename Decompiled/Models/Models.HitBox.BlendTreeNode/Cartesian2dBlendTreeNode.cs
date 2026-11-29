using System;
using System.Collections.Generic;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode;

public class Cartesian2dBlendTreeNode : IBlendTreeNode
{
	public IBlendTreeNode[] Nodes { get; }

	public float[] Points { get; }

	public int Arg0 { get; }

	public float Arg0MinValue { get; }

	public float Arg0MaxValue { get; }

	public int Arg1 { get; }

	public float Arg1MinValue { get; }

	public float Arg1MaxValue { get; }

	public float[] OffsetsData { get; }

	public Cartesian2dBlendTreeNode(IBlendTreeNode[] nodes, float[] points, int arg0, float arg0MinValue, float arg0MaxValue, int arg1, float arg1MinValue, float arg1MaxValue, float[] offsetsData)
	{
	}

	public void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, List<(AnimationClip AnimationClip, float Weight)> result)
	{
	}

	private void CalculateWeightsForPoint(float px, float py, Span<float> result)
	{
	}
}
