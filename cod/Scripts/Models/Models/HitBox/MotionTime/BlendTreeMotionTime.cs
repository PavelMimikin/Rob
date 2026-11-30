using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Models.BattleCharacter;

namespace Models.HitBox.MotionTime
{
	public class BlendTreeMotionTime : EnumItem
	{
		private static readonly Enum<BlendTreeMotionTime> _enum;

		private readonly Func<long, BattleCharacterModel, float> _calculateFunc;

		public static readonly BlendTreeMotionTime AverageFrame;

		public static readonly BlendTreeMotionTime AnimationClip;

		public static readonly BlendTreeMotionTime AnimationClipLoop;

		public static readonly BlendTreeMotionTime ArrestedIn;

		public static readonly BlendTreeMotionTime ArrestedOut;

		public static readonly BlendTreeMotionTime Arresting;

		public static readonly BlendTreeMotionTime ArrestingInterrupt;

		public static readonly BlendTreeMotionTime BecomeRobberPreCast;

		public static readonly BlendTreeMotionTime BecomeRobberPostCast;

		public static readonly BlendTreeMotionTime EmotionPreCast;

		public static readonly BlendTreeMotionTime EmotionCast;

		public static readonly BlendTreeMotionTime Knockdown;

		public static readonly BlendTreeMotionTime KnockoutIn;

		public static readonly BlendTreeMotionTime KnockoutOut;

		public static readonly BlendTreeMotionTime Reviving;

		public static readonly BlendTreeMotionTime UseItemPreCast;

		public static readonly BlendTreeMotionTime UseItemPostCast;

		public static readonly BlendTreeMotionTime ForceArrest;

		public static readonly BlendTreeMotionTime ArrestedInKnockout;

		public static ReadOnlyEnum<BlendTreeMotionTime> Enum
		{
			get
			{
				return null;
			}
		}

		private BlendTreeMotionTime(string id, Func<long, BattleCharacterModel, float> calculateFunc)
			: base(null, 0)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float Calculate(long now, BattleCharacterModel character)
		{
			return 0f;
		}
	}
}
