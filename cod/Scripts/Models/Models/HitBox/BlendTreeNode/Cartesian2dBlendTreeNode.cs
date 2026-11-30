using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.HitBox.Animation;

namespace Models.HitBox.BlendTreeNode
{
	public class Cartesian2dBlendTreeNode : IBlendTreeNode
	{
		[CompilerGenerated]
		private readonly IBlendTreeNode[] _003CNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float[] _003CPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArg0_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArg0MinValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArg0MaxValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArg1_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArg1MinValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CArg1MaxValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float[] _003COffsetsData_003Ek__BackingField;

		public IBlendTreeNode[] Nodes
		{
			[CompilerGenerated]
			get
			{
				return _003CNodes_003Ek__BackingField;
			}
		}

		public float[] Points
		{
			[CompilerGenerated]
			get
			{
				return _003CPoints_003Ek__BackingField;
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

		public int Arg1
		{
			[CompilerGenerated]
			get
			{
				return _003CArg1_003Ek__BackingField;
			}
		}

		public float Arg1MinValue
		{
			[CompilerGenerated]
			get
			{
				return _003CArg1MinValue_003Ek__BackingField;
			}
		}

		public float Arg1MaxValue
		{
			[CompilerGenerated]
			get
			{
				return _003CArg1MaxValue_003Ek__BackingField;
			}
		}

		public float[] OffsetsData
		{
			[CompilerGenerated]
			get
			{
				return _003COffsetsData_003Ek__BackingField;
			}
		}

		public Cartesian2dBlendTreeNode(IBlendTreeNode[] nodes, float[] points, int arg0, float arg0MinValue, float arg0MaxValue, int arg1, float arg1MinValue, float arg1MaxValue, float[] offsetsData)
		{
		}

		public void CollectAnimationClips(ReadOnlySpan<float> args, float nodeWeight, [TupleElementNames(new string[] { "AnimationClip", "Weight" })] List<ValueTuple<AnimationClip, float>> result)
		{
		}

		private void CalculateWeightsForPoint(float px, float py, Span<float> result)
		{
		}
	}
}
