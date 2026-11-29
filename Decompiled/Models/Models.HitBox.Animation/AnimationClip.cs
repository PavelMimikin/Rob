using System.Collections.Generic;

namespace Models.HitBox.Animation;

public class AnimationClip
{
	public AnimationClipFrame[] Frames { get; }

	public float[] NormalizedTime { get; }

	public float[] IntervalInvLengths { get; }

	public long Duration { get; }

	public AnimationClip(AnimationClipFrame[] frames, float[] normalizedTime, float[] intervalInvLengths, long duration)
	{
	}

	public void CollectAnimationClipFrames(float normalizedTime, float animationClipWeight, List<(AnimationClipFrame AnimationClipFrame, float Weight)> result)
	{
	}
}
