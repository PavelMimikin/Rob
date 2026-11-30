using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode
{
	public class Linear1dBlendTreeNode : IBlendTreeNode
	{
		[CompilerGenerated]
		private readonly IBlendTreeNode[] _003CNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float[] _003CWeights_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArg0_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArg0MinValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArg0MaxValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float[] _003CIntervalInvLengths_003Ek__BackingField;

		public IBlendTreeNode[] Nodes
		{
			[CompilerGenerated]
			get
			{
				return _003CNodes_003Ek__BackingField;
			}
		}

		public float[] Weights
		{
			[CompilerGenerated]
			get
			{
				return _003CWeights_003Ek__BackingField;
			}
		}

		public int Arg0
		{
			[CompilerGenerated]
			get
			{
				return _003CArg0_003Ek__BackingField;
			}
		}

		public float Arg0MinValue
		{
			[CompilerGenerated]
			get
			{
				return _003CArg0MinValue_003Ek__BackingField;
			}
		}

		public float Arg0MaxValue
		{
			[CompilerGenerated]
			get
			{
				return _003CArg0MaxValue_003Ek__BackingField;
			}
		}

		public float[] IntervalInvLengths
		{
			[CompilerGenerated]
			get
			{
				return _003CIntervalInvLengths_003Ek__BackingField;
			}
		}

		public Linear1dBlendTreeNode(IBlendTreeNode[] nodes, float[] weights, int arg0, float arg0MinValue, float arg0MaxValue, float[] intervalInvLengths)
		{
		}

		public void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, [TupleElementNames(new string[] { "AnimationClip", "Weight" })] List<ValueTuple<AnimationClip, float>> result)
		{
		}
	}
}
