using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.HitBox.SkeletonAnimationState;

namespace Models.References.Character
{
	public class BattleCharacterAnimatorStateDescription : EnumItem
	{
		private static readonly Enum<BattleCharacterAnimatorStateDescription> _enum;

		private readonly Lazy<IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationState>> _skeletonAnimationStates;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CIdle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CMovement_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CJump_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CFalling_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CGroundedIdle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CJumpInMotion_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CFallingInMotion_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CJumpInSprint_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CFallingInSprint_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CGroundedInMotion_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CGroundedInSprint_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideCarDriver_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideCarPassenger_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideCarStartingEngine_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideHelicopterDriver_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideHelicopterPassenger_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideSportCarDriver_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideSportCarPassenger_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CInsideSportCarStartingEngine_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CUseMedKit_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CUseMedKitFinish_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockdownInKnockout_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockoutInMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockoutInFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockoutInCrouchMale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockoutInCrouchFemale_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockoutOut_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CArresting_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CArrestingInterrupt_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CArrestedIdle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CArrestedIn_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CArrestedOut_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockdownForward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockdownBackward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockdownArrestedForward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CKnockdownArrestedBackward_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CSurrenderMovement_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CBecomeRobberStandPreCast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CBecomeRobberStandPostCast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CBecomeRobberCrouchPreCast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CBecomeRobberCrouchPostCast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CBecomeRobberCast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CUnlocking_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CReviving_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CSwimmingIdle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CSwimmingMovement_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CSwimmingKnockdown_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CSwimmingFallToWater_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CEmotionPreCast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CEmotionCast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CForceArresting_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CArrestedInKnockout_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BattleCharacterAnimatorStateDescription _003CDiggingInTrashCan_003Ek__BackingField;

		public static ReadOnlyEnum<BattleCharacterAnimatorStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BattleCharacterAnimatorStateDescription Idle
		{
			[CompilerGenerated]
			get
			{
				return _003CIdle_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription Movement
		{
			[CompilerGenerated]
			get
			{
				return _003CMovement_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription Jump
		{
			[CompilerGenerated]
			get
			{
				return _003CJump_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription Falling
		{
			[CompilerGenerated]
			get
			{
				return _003CFalling_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription GroundedIdle
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundedIdle_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription JumpInMotion
		{
			[CompilerGenerated]
			get
			{
				return _003CJumpInMotion_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription FallingInMotion
		{
			[CompilerGenerated]
			get
			{
				return _003CFallingInMotion_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription JumpInSprint
		{
			[CompilerGenerated]
			get
			{
				return _003CJumpInSprint_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription FallingInSprint
		{
			[CompilerGenerated]
			get
			{
				return _003CFallingInSprint_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription GroundedInMotion
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundedInMotion_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription GroundedInSprint
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundedInSprint_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideCarDriver
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideCarDriver_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideCarPassenger
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideCarPassenger_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideCarStartingEngine
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideCarStartingEngine_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideHelicopterDriver
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideHelicopterDriver_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideHelicopterPassenger
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideHelicopterPassenger_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideSportCarDriver
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideSportCarDriver_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideSportCarPassenger
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideSportCarPassenger_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription InsideSportCarStartingEngine
		{
			[CompilerGenerated]
			get
			{
				return _003CInsideSportCarStartingEngine_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription UseMedKit
		{
			[CompilerGenerated]
			get
			{
				return _003CUseMedKit_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription UseMedKitFinish
		{
			[CompilerGenerated]
			get
			{
				return _003CUseMedKitFinish_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockdownInKnockout
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownInKnockout_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockoutInMale
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutInMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockoutInFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutInFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockoutInCrouchMale
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutInCrouchMale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockoutInCrouchFemale
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutInCrouchFemale_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockoutOut
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutOut_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription Arresting
		{
			[CompilerGenerated]
			get
			{
				return _003CArresting_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription ArrestingInterrupt
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestingInterrupt_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription ArrestedIdle
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestedIdle_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription ArrestedIn
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestedIn_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription ArrestedOut
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestedOut_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockdownForward
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownForward_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockdownBackward
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownBackward_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockdownArrestedForward
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownArrestedForward_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription KnockdownArrestedBackward
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockdownArrestedBackward_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription SurrenderMovement
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderMovement_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription BecomeRobberStandPreCast
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberStandPreCast_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription BecomeRobberStandPostCast
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberStandPostCast_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription BecomeRobberCrouchPreCast
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberCrouchPreCast_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription BecomeRobberCrouchPostCast
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberCrouchPostCast_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription BecomeRobberCast
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberCast_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription Unlocking
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlocking_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription Reviving
		{
			[CompilerGenerated]
			get
			{
				return _003CReviving_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription SwimmingIdle
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingIdle_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription SwimmingMovement
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingMovement_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription SwimmingKnockdown
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingKnockdown_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription SwimmingFallToWater
		{
			[CompilerGenerated]
			get
			{
				return _003CSwimmingFallToWater_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription EmotionPreCast
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionPreCast_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription EmotionCast
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionCast_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription ForceArresting
		{
			[CompilerGenerated]
			get
			{
				return _003CForceArresting_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription ArrestedInKnockout
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestedInKnockout_003Ek__BackingField;
			}
		}

		public static BattleCharacterAnimatorStateDescription DiggingInTrashCan
		{
			[CompilerGenerated]
			get
			{
				return _003CDiggingInTrashCan_003Ek__BackingField;
			}
		}

		private BattleCharacterAnimatorStateDescription(string id, IReadOnlyDictionary<BattleCharacterAnimatorLayerDescription, ISkeletonAnimationState> skeletonAnimationStates)
			: base(null, 0)
		{
		}

		public ISkeletonAnimationState GetSkeletonAnimationState(BattleCharacterAnimatorLayerDescription layer)
		{
			return null;
		}
	}
}
