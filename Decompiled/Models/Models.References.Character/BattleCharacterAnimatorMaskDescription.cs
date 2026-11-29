using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.HitBox.SkeletonAnimationMask;

namespace Models.References.Character;

public class BattleCharacterAnimatorMaskDescription : EnumItem
{
	private static readonly Enum<BattleCharacterAnimatorMaskDescription> _enum;

	private readonly Lazy<IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationMask>> _skeletonAnimationMasks;

	public static ReadOnlyEnum<BattleCharacterAnimatorMaskDescription> Enum => null;

	public static BattleCharacterAnimatorMaskDescription Empty { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackUnarmedMale { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackPistolMale { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackRifleMale { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackMP7Male { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackP90Male { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackVectorMale { get; }

	public static BattleCharacterAnimatorMaskDescription BreakColliderUnarmedMale { get; }

	public static BattleCharacterAnimatorMaskDescription ThrowActionMale { get; }

	public static BattleCharacterAnimatorMaskDescription LootNodeGrab { get; }

	public static BattleCharacterAnimatorMaskDescription ThrowAimingMale { get; }

	public static BattleCharacterAnimatorMaskDescription ThrowAimingFemale { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackUnarmedFemale { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackPistolFemale { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackRifleFemale { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackMP7Female { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackP90Female { get; }

	public static BattleCharacterAnimatorMaskDescription MeleeAttackVectorFemale { get; }

	public static BattleCharacterAnimatorMaskDescription BreakColliderUnarmedFemale { get; }

	public static BattleCharacterAnimatorMaskDescription ThrowActionFemale { get; }

	private BattleCharacterAnimatorMaskDescription(string id, IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationMask> skeletonAnimationMasks)
		: base(null, 0)
	{
	}

	public ISkeletonAnimationMask GetSkeletonAnimationMask(BattleCharacterAnimatorLayerDescription layer)
	{
		return null;
	}
}
