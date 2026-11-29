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

namespace Game.Battle.EntityModel.BattleCharacter;

public abstract class CharacterClientModel
{
	public MovementTimeline MovementTimeline { get; }

	public RotationTimeline LookRotationTimeline { get; }

	public RotationTimeline RotationTimeline { get; }

	public MovementModel Movement { get; }

	public SetMovementModel SetMovement { get; }

	public CharacterRotationModel RotationModel { get; }

	public CharacterRotationModel RotationInterpolated { get; }

	public CharacterRelativeVelocityModel RelativeVelocityModel { get; }

	public CharacterMovementIntentionDirectionModel MovementIntentionDirectionModel { get; protected set; }

	public BattleCharacterHitsModel SelfHitsModel { get; }

	public StateAnimationModel StateAnimationModel { get; }

	public CharacterReloadingModel CharacterReloadingModel { get; }

	public CharacterCrouchModel CharacterCrouchModel { get; }

	public SelectedItemModel SelectedItemModel { get; }

	public CharacterHeadManualControlRulesModel CharacterHeadManualControlRulesModel { get; }

	public CharacterArmedModel CharacterArmedModel { get; }

	public CharacterTurningModel CharacterTurningModel { get; }

	public BattleCharacterVisibleModel VisibleModel { get; }

	public CharacterVelocityModel VelocityModel { get; }

	public CharacterSexModel SexModel { get; }

	public IsHiddenModel IsHiddenModel { get; }

	public CharacterFireModel CharacterFireModel { get; }

	public CharacterMeleeAttackProgressModel MeleeAttackProgressModel { get; }

	public BlendArgs BlendArgs { get; }

	public CharacterAimingModel CharacterAimingModel { get; }

	public CharacterFirstFootstepSoundModel FirstFootstepSoundModel { get; }

	public CharacterUnderGasModel CharacterUnderGasModel { get; }

	public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleSkinLoadingModel { get; }

	public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleSkinLoadingModel { get; }

	public CharacterCustomizationViewModel CharacterCustomizationViewModel { get; }

	public CharacterCustomizationModel CharacterCustomizationModel { get; }

	public CharacterUseItemModel CharacterUseItemModel { get; }

	public CompositeSharedMaterialsProvider CompositeMaterialsProvider { get; }

	public CharacterWaterZonesModel CharacterWaterZonesModel { get; }

	public float SqrDistanceToPlayer { get; set; }

	protected CharacterClientModel(BattleCharacterModel serverModel)
	{
	}
}
