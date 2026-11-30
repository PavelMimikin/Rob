using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.HitBox.Animation
{
	public class AnimationClip
	{
		[CompilerGenerated]
		private readonly AnimationClipFrame[] _003CFrames_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float[] _003CNormalizedTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float[] _003CIntervalInvLengths_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDuration_003Ek__BackingField;

		public AnimationClipFrame[] Frames
		{
			[CompilerGenerated]
			get
			{
				return _003CFrames_003Ek__BackingField;
			}
		}

		public float[] NormalizedTime
		{
			[CompilerGenerated]
			get
			{
				return _003CNormalizedTime_003Ek__BackingField;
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

		public long Duration
		{
			[CompilerGenerated]
			get
			{
				return _003CDuration_003Ek__BackingField;
			}
		}

		public AnimationClip(AnimationClipFrame[] frames, float[] normalizedTime, float[] intervalInvLengths, long duration)
		{
		}

		public void CollectAnimationClipFrames(float normalizedTime, float animationClipWeight, [TupleElementNames(new string[] { "AnimationClipFrame", "Weight" })] List<ValueTuple<AnimationClipFrame, float>> result)
		{
		}
	}
}
