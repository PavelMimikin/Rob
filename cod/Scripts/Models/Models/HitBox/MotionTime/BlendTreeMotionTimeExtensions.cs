using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.HitBox.Animation;
using Models.HitBox.BlendTreeNode;
using Models.Models.BattleCharacter;
using Models.Models.BecomeRobber;
using Models.Models.Knockout;

namespace Models.HitBox.MotionTime
{
	public static class BlendTreeMotionTimeExtensions
	{
		[TupleElementNames(new string[] { "AnimationClip", "Weight" })]
		private static readonly List<ValueTuple<AnimationClip, float>> _animationClips;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsNativeMotionTime(BlendTreeMotionTime motionTime)
		{
			return false;
		}

		public static long CalculateDurationForBlendTree(IBlendTreeNode blendTreeNode)
		{
			return 0L;
		}

		public static long CalculateDurationForBlendTree(IBlendTreeNode blendTreeNode, ReadOnlySpan<float> blendTreeArgs)
		{
			return 0L;
		}

		public static long CalculateDurationForAnimationClips([TupleElementNames(new string[] { "AnimationClip", "Weight" })] List<ValueTuple<AnimationClip, float>> animationClips)
		{
			return 0L;
		}

		public static float CalculateAverageFrame(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateAnimationClip(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateAnimationClipLoop(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		private static float CalculateAnimationClipNormalizedTimeNotClamped(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateArrestedIn(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateArrestedOut(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateArresting(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateArrestingInterrupt(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateForceArrest(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateArrestedInKnockout(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateBecomeRobberPreCast(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateBecomeRobberPreCast(long now, BecomeRobberModel becomeRobberModel)
		{
			return 0f;
		}

		public static float CalculateBecomeRobberPostCast(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateBecomeRobberPostCast(long now, BecomeRobberModel becomeRobberModel)
		{
			return 0f;
		}

		public static float CalculateEmotionPreCast(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateEmotionCast(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateKnockdown(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateKnockoutIn(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateKnockoutIn(long now, KnockoutModel knockout)
		{
			return 0f;
		}

		public static float CalculateKnockoutOut(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateReviving(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateUseItemPreCast(long now, BattleCharacterModel character)
		{
			return 0f;
		}

		public static float CalculateUseItemPostCast(long now, BattleCharacterModel character)
		{
			return 0f;
		}
	}
}
