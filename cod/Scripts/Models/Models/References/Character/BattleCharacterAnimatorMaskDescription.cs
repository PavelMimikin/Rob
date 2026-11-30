using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.HitBox.SkeletonAnimationMask;

namespace Models.References.Character
{
	public class BattleCharacterAnimatorMaskDescription : EnumItem
	{
		private static readonly Enum<BattleCharacterAnimatorMaskDescription> _enum;

		private readonly Lazy<IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationMask>> _skeletonAnimationMasks;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackUnarmedMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackPistolMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackRifleMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackMP7Male_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackP90Male_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackVectorMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CBreakColliderUnarmedMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CThrowActionMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CLootNodeGrab_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CThrowAimingMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CThrowAimingFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackUnarmedFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackPistolFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackRifleFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackMP7Female_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackP90Female_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CMeleeAttackVectorFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CBreakColliderUnarmedFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorMaskDescription _003CThrowActionFemale_003Ek__BackingField;

		public static ReadOnlyEnum<BattleCharacterAnimatorMaskDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattleCharacterAnimatorMaskDescription Empty
		{
			[CompilerGenerated]
			get
			{
				return _003CEmpty_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackUnarmedMale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackUnarmedMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackPistolMale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackPistolMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackRifleMale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackRifleMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackMP7Male
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackMP7Male_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackP90Male
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackP90Male_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackVectorMale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackVectorMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription BreakColliderUnarmedMale
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakColliderUnarmedMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription ThrowActionMale
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowActionMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription LootNodeGrab
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodeGrab_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription ThrowAimingMale
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowAimingMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription ThrowAimingFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowAimingFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackUnarmedFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackUnarmedFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackPistolFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackPistolFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackRifleFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackRifleFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackMP7Female
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackMP7Female_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackP90Female
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackP90Female_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription MeleeAttackVectorFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackVectorFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription BreakColliderUnarmedFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakColliderUnarmedFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorMaskDescription ThrowActionFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CThrowActionFemale_003Ek__BackingField;
			}
		}

		private BattleCharacterAnimatorMaskDescription(string id, IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationMask> skeletonAnimationMasks)
			: base(null, 0)
		{
		}

		public ISkeletonAnimationMask GetSkeletonAnimationMask(BattleCharacterAnimatorLayerDescription layer)
		{
			return null;
		}
	}
}
