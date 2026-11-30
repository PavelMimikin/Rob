using Content.ContentWrappers;
using Game.Battle.Entities.BattleCharacter.Customize.Views;
using Game.Battle.Entities.BattleCharacter.MeleeAttack;
using Game.Battle.Entities.BattleCharacter.Soaking;
using Game.Battle.Entities.BattleCharacter.SoundHandling.Views;
using Game.Battle.Entities.BattleCharacter.Updaters;
using Game.Battle.Entities.Player.BattleAssistance;
using Game.Battle.Entities.Plot.CashLoot;
using Game.Battle.EntityModel.BattleCharacter.Equipment;
using Game.Battle.EntityModel.BattleCharacter.Location;
using Game.Battle.EntityModel.BattleCharacter.SoundHandling;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Target;
using Game.Global.SkinCenter.Customization.Views;
using UnityEngine;
using Utils.LightProbesManager;
using Utils.UiState;

namespace Game.Battle.EntityModel.BattleCharacter.Views
{
	public class BattleCharacterEntityView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private MonoBehaviour[] _disposables;

		[field: SerializeField]
		public CharacterMovementView MovementView { get; private set; }

		[field: SerializeField]
		public CharacterAnimationView AnimationView { get; private set; }

		[field: SerializeField]
		public CharacterWithWeaponAnimationView WithWeaponAnimationView { get; private set; }

		[field: SerializeField]
		public DebugLookDirectionView DebugLookDirectionView { get; private set; }

		[field: SerializeField]
		public DebugShotPositionView DebugShotPositionView { get; private set; }

		[field: SerializeField]
		public Transform WeaponParent { get; private set; }

		[field: SerializeField]
		public Transform UsableItemParent { get; private set; }

		[field: SerializeField]
		public Transform FollowCamera { get; private set; }

		[field: SerializeField]
		public Transform FollowCameraCloseToGround { get; private set; }

		[field: SerializeField]
		public Transform FollowCameraKnockout { get; private set; }

		[field: SerializeField]
		public Transform FollowCameraVehicle { get; private set; }

		[field: SerializeField]
		public Transform FollowCameraVehicleSpring { get; private set; }

		[field: SerializeField]
		public Transform LookRotation { get; private set; }

		[field: SerializeField]
		public Transform PlayerWeaponParent { get; private set; }

		[field: SerializeField]
		public Transform SetWeaponParent { get; private set; }

		[field: SerializeField]
		public Transform GlassBreakerParent { get; private set; }

		[field: SerializeField]
		public PlayerWeaponAnimationView PlayerWeaponAnimationView { get; private set; }

		[field: SerializeField]
		public Transform AfakSuppliesParent { get; private set; }

		[field: SerializeField]
		public RendersVisibleView RendersVisibleView { get; private set; }

		[field: SerializeField]
		public CharacterCustomizationView CustomizationView { get; private set; }

		[field: SerializeField]
		public BattleCharacterCustomizationView BattleCustomizationView { get; private set; }

		[field: SerializeField]
		public LightProbeReceiver LightProbeReceiver { get; private set; }

		[field: SerializeField]
		public HidingInteractionView HidingInteractionView { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public CapsuleCollider TargetCollider { get; private set; }

		[field: SerializeField]
		public Transform HeadPosition { get; private set; }

		[field: SerializeField]
		public HandcuffEventView HandcuffEventView { get; private set; }

		[field: SerializeField]
		public SpineAdaptationManualBehavior SpineAdaptationManualBehavior { get; private set; }

		[field: SerializeField]
		public HeadAdaptationManualBehavior NeckAdaptationManualBehavior { get; private set; }

		[field: SerializeField]
		public HeadAdaptationManualBehavior HeadAdaptationManualBehavior { get; private set; }

		[field: SerializeField]
		public DroppedItemAnimationHelperManualBehavior DroppedItemAnimationHelperManualBehavior { get; private set; }

		[field: SerializeField]
		public Transform CargoParentRight { get; private set; }

		[field: SerializeField]
		public Transform CargoParentLeft { get; private set; }

		[field: SerializeField]
		public EnumStateElement<BodyPose> BodyPoseStateGroup { get; private set; }

		[field: SerializeField]
		public SoakingBoundsView WetnessBoundsView { get; private set; }

		[field: SerializeField]
		public BattleAssistanceTargetView BattleAssistanceView { get; private set; }

		[field: SerializeField]
		public ParticleSystem WaterEffectsParticleSystem { get; private set; }

		[field: Header("Sound")]
		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		[field: SerializeField]
		public GameObject FootstepSoundEmitter { get; private set; }

		[field: SerializeField]
		public AkGameObj SoundEmitterAkObject { get; private set; }

		[field: SerializeField]
		public AkRoomAwareObject RoomVisitor { get; private set; }

		[field: SerializeField]
		public CashZoneSoundView CashZoneSoundView { get; private set; }

		[field: Space]
		[field: SerializeField]
		public CharacterFootstepsEventView FootstepsEventView { get; private set; }

		[field: SerializeField]
		public FootstepWhenTurningEventView FootstepWhenTurningEventView { get; private set; }

		public void Update()
		{
		}

		private void IKUpdate()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
