using System.Runtime.CompilerServices;
using Game.Battle.CharacterFirstFootstepSound;
using Game.Battle.Entities.BattleCharacter.Affliction;
using Game.Battle.Entities.BattleCharacter.Equipment;
using Game.Battle.Entities.BattleCharacter.MeleeAttack;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.Entities.BattleCharacter.Soaking;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Game.Battle.EntityModel.BattleCharacter.Customize;
using Game.Battle.EntityModel.BattleCharacter.HeadManualControl;
using Game.Battle.EntityModel.BattleCharacter.Hit;
using Game.Battle.EntityModel.BattleCharacter.Location;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.BattleCharacter.Reloading;
using Game.Battle.EntityModel.BattleCharacter.Rotation;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Global.Character;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.Customization.Views;
using IK;
using Models.Models.BattleCharacter;
using Utils.LightProbesManager;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public abstract class CharacterClientModel
	{
		[CompilerGenerated]
		private readonly MovementTimeline _003CMovementTimeline_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RotationTimeline _003CLookRotationTimeline_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RotationTimeline _003CRotationTimeline_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MovementModel _003CMovement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetMovementModel _003CSetMovement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterRotationModel _003CRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterRotationModel _003CRotationInterpolated_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterRelativeVelocityModel _003CRelativeVelocityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterHitsModel _003CSelfHitsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StateAnimationModel _003CStateAnimationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterReloadingModel _003CCharacterReloadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCrouchModel _003CCharacterCrouchModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SelectedItemModel _003CSelectedItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterHeadManualControlRulesModel _003CCharacterHeadManualControlRulesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterArmedModel _003CCharacterArmedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterTurningModel _003CCharacterTurningModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterVisibleModel _003CVisibleModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterVelocityModel _003CVelocityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSexModel _003CSexModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IsHiddenModel _003CIsHiddenModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterFireModel _003CCharacterFireModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterMeleeAttackProgressModel _003CMeleeAttackProgressModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BlendArgs _003CBlendArgs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterAimingModel _003CCharacterAimingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterFirstFootstepSoundModel _003CFirstFootstepSoundModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterUnderGasModel _003CCharacterUnderGasModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<CustomizationMaleSnapshotModel> _003CMaleSkinLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> _003CFemaleSkinLoadingModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCustomizationViewModel _003CCharacterCustomizationViewModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterCustomizationModel _003CCharacterCustomizationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterUseItemModel _003CCharacterUseItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompositeSharedMaterialsProvider _003CCompositeMaterialsProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterWaterZonesModel _003CCharacterWaterZonesModel_003Ek__BackingField;

		public MovementTimeline MovementTimeline
		{
			[CompilerGenerated]
			get
			{
				return _003CMovementTimeline_003Ek__BackingField;
			}
		}

		public RotationTimeline LookRotationTimeline
		{
			[CompilerGenerated]
			get
			{
				return _003CLookRotationTimeline_003Ek__BackingField;
			}
		}

		public RotationTimeline RotationTimeline
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationTimeline_003Ek__BackingField;
			}
		}

		public MovementModel Movement
		{
			[CompilerGenerated]
			get
			{
				return _003CMovement_003Ek__BackingField;
			}
		}

		public SetMovementModel SetMovement
		{
			[CompilerGenerated]
			get
			{
				return _003CSetMovement_003Ek__BackingField;
			}
		}

		public CharacterRotationModel RotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationModel_003Ek__BackingField;
			}
		}

		public CharacterRotationModel RotationInterpolated
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationInterpolated_003Ek__BackingField;
			}
		}

		public CharacterRelativeVelocityModel RelativeVelocityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRelativeVelocityModel_003Ek__BackingField;
			}
		}

		public CharacterMovementIntentionDirectionModel MovementIntentionDirectionModel { get; protected set; }

		public BattleCharacterHitsModel SelfHitsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSelfHitsModel_003Ek__BackingField;
			}
		}

		public StateAnimationModel StateAnimationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStateAnimationModel_003Ek__BackingField;
			}
		}

		public CharacterReloadingModel CharacterReloadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterReloadingModel_003Ek__BackingField;
			}
		}

		public CharacterCrouchModel CharacterCrouchModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterCrouchModel_003Ek__BackingField;
			}
		}

		public SelectedItemModel SelectedItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedItemModel_003Ek__BackingField;
			}
		}

		public CharacterHeadManualControlRulesModel CharacterHeadManualControlRulesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterHeadManualControlRulesModel_003Ek__BackingField;
			}
		}

		public CharacterArmedModel CharacterArmedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterArmedModel_003Ek__BackingField;
			}
		}

		public CharacterTurningModel CharacterTurningModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterTurningModel_003Ek__BackingField;
			}
		}

		public BattleCharacterVisibleModel VisibleModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVisibleModel_003Ek__BackingField;
			}
		}

		public CharacterVelocityModel VelocityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocityModel_003Ek__BackingField;
			}
		}

		public CharacterSexModel SexModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSexModel_003Ek__BackingField;
			}
		}

		public IsHiddenModel IsHiddenModel
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHiddenModel_003Ek__BackingField;
			}
		}

		public CharacterFireModel CharacterFireModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFireModel_003Ek__BackingField;
			}
		}

		public CharacterMeleeAttackProgressModel MeleeAttackProgressModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMeleeAttackProgressModel_003Ek__BackingField;
			}
		}

		public BlendArgs BlendArgs
		{
			[CompilerGenerated]
			get
			{
				return _003CBlendArgs_003Ek__BackingField;
			}
		}

		public CharacterAimingModel CharacterAimingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterAimingModel_003Ek__BackingField;
			}
		}

		public CharacterFirstFootstepSoundModel FirstFootstepSoundModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstFootstepSoundModel_003Ek__BackingField;
			}
		}

		public CharacterUnderGasModel CharacterUnderGasModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterUnderGasModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleSkinLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMaleSkinLoadingModel_003Ek__BackingField;
			}
		}

		public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleSkinLoadingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFemaleSkinLoadingModel_003Ek__BackingField;
			}
		}

		public CharacterCustomizationViewModel CharacterCustomizationViewModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterCustomizationViewModel_003Ek__BackingField;
			}
		}

		public CharacterCustomizationModel CharacterCustomizationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterCustomizationModel_003Ek__BackingField;
			}
		}

		public CharacterUseItemModel CharacterUseItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterUseItemModel_003Ek__BackingField;
			}
		}

		public CompositeSharedMaterialsProvider CompositeMaterialsProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CCompositeMaterialsProvider_003Ek__BackingField;
			}
		}

		public CharacterWaterZonesModel CharacterWaterZonesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterWaterZonesModel_003Ek__BackingField;
			}
		}

		public float SqrDistanceToPlayer { get; set; }

		protected CharacterClientModel(BattleCharacterModel serverModel)
		{
		}
	}
}
