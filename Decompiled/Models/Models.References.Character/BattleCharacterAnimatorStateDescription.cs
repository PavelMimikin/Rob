using System;
using System.Collections.Generic;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.HitBox.SkeletonAnimationState;

namespace Models.References.Character;

public class BattleCharacterAnimatorStateDescription : EnumItem
{
	private static readonly Enum<BattleCharacterAnimatorStateDescription> _enum;

	private readonly Lazy<IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationState>> _skeletonAnimationStates;

	public static ReadOnlyEnum<BattleCharacterAnimatorStateDescription> Enum => null;

	public static BattleCharacterAnimatorStateDescription Idle { get; }

	public static BattleCharacterAnimatorStateDescription Movement { get; }

	public static BattleCharacterAnimatorStateDescription Jump { get; }

	public static BattleCharacterAnimatorStateDescription Falling { get; }

	public static BattleCharacterAnimatorStateDescription GroundedIdle { get; }

	public static BattleCharacterAnimatorStateDescription JumpInMotion { get; }

	public static BattleCharacterAnimatorStateDescription FallingInMotion { get; }

	public static BattleCharacterAnimatorStateDescription JumpInSprint { get; }

	public static BattleCharacterAnimatorStateDescription FallingInSprint { get; }

	public static BattleCharacterAnimatorStateDescription GroundedInMotion { get; }

	public static BattleCharacterAnimatorStateDescription GroundedInSprint { get; }

	public static BattleCharacterAnimatorStateDescription InsideCarDriver { get; }

	public static BattleCharacterAnimatorStateDescription InsideCarPassenger { get; }

	public static BattleCharacterAnimatorStateDescription InsideCarStartingEngine { get; }

	public static BattleCharacterAnimatorStateDescription InsideHelicopterDriver { get; }

	public static BattleCharacterAnimatorStateDescription InsideHelicopterPassenger { get; }

	public static BattleCharacterAnimatorStateDescription InsideSportCarDriver { get; }

	public static BattleCharacterAnimatorStateDescription InsideSportCarPassenger { get; }

	public static BattleCharacterAnimatorStateDescription InsideSportCarStartingEngine { get; }

	public static BattleCharacterAnimatorStateDescription UseMedKit { get; }

	public static BattleCharacterAnimatorStateDescription UseMedKitFinish { get; }

	public static BattleCharacterAnimatorStateDescription KnockdownInKnockout { get; }

	public static BattleCharacterAnimatorStateDescription KnockoutInMale { get; }

	public static BattleCharacterAnimatorStateDescription KnockoutInFemale { get; }

	public static BattleCharacterAnimatorStateDescription KnockoutInCrouchMale { get; }

	public static BattleCharacterAnimatorStateDescription KnockoutInCrouchFemale { get; }

	public static BattleCharacterAnimatorStateDescription KnockoutOut { get; }

	public static BattleCharacterAnimatorStateDescription Arresting { get; }

	public static BattleCharacterAnimatorStateDescription ArrestingInterrupt { get; }

	public static BattleCharacterAnimatorStateDescription ArrestedIdle { get; }

	public static BattleCharacterAnimatorStateDescription ArrestedIn { get; }

	public static BattleCharacterAnimatorStateDescription ArrestedOut { get; }

	public static BattleCharacterAnimatorStateDescription KnockdownForward { get; }

	public static BattleCharacterAnimatorStateDescription KnockdownBackward { get; }

	public static BattleCharacterAnimatorStateDescription KnockdownArrestedForward { get; }

	public static BattleCharacterAnimatorStateDescription KnockdownArrestedBackward { get; }

	public static BattleCharacterAnimatorStateDescription SurrenderMovement { get; }

	public static BattleCharacterAnimatorStateDescription BecomeRobberStandPreCast { get; }

	public static BattleCharacterAnimatorStateDescription BecomeRobberStandPostCast { get; }

	public static BattleCharacterAnimatorStateDescription BecomeRobberCrouchPreCast { get; }

	public static BattleCharacterAnimatorStateDescription BecomeRobberCrouchPostCast { get; }

	public static BattleCharacterAnimatorStateDescription BecomeRobberCast { get; }

	public static BattleCharacterAnimatorStateDescription Unlocking { get; }

	public static BattleCharacterAnimatorStateDescription Reviving { get; }

	public static BattleCharacterAnimatorStateDescription SwimmingIdle { get; }

	public static BattleCharacterAnimatorStateDescription SwimmingMovement { get; }

	public static BattleCharacterAnimatorStateDescription SwimmingKnockdown { get; }

	public static BattleCharacterAnimatorStateDescription SwimmingFallToWater { get; }

	public static BattleCharacterAnimatorStateDescription EmotionPreCast { get; }

	public static BattleCharacterAnimatorStateDescription EmotionCast { get; }

	public static BattleCharacterAnimatorStateDescription ForceArresting { get; }

	public static BattleCharacterAnimatorStateDescription ArrestedInKnockout { get; }

	public static BattleCharacterAnimatorStateDescription DiggingInTrashCan { get; }

	private BattleCharacterAnimatorStateDescription(string id, IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationState> skeletonAnimationStates)
		: base(null, 0)
	{
	}

	public ISkeletonAnimationState GetSkeletonAnimationState(BattleCharacterAnimatorLayerDescription layer)
	{
		return null;
	}
}
