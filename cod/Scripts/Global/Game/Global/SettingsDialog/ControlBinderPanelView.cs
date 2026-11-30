using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SettingsDialog
{
	public class ControlBinderPanelView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizedString BindControlDialogTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString BindControlDialogDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString MatchingActionFoundDialogTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString MatchingActionFoundDialogDescription { get; private set; }

		[field: Header("Movements")]
		[field: SerializeField]
		public ControlActionBinderView MoveForward { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView MoveBackward { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView MoveLeft { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView MoveRight { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Jump { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Crouch { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Sprint { get; private set; }

		[field: Header("Battle")]
		[field: SerializeField]
		public ControlActionBinderView Shot { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Aim { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView TurnAimMode { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView AimShoulder { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Reloading { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Weapon1 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Weapon2 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView QuickSlot1 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView QuickSlot2 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView QuickSlot3 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView QuickSlot4 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView NextSlot { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView PrevSlot { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView RemoveWeapon { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HandAttack { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Surrender { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OfferBribe { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Bollard { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView PingMark { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView BecomeRobber { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView DropCargo { get; private set; }

		[field: Header("Car")]
		[field: SerializeField]
		public ControlActionBinderView CarMoveForward { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView CarMoveBackward { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView CarMoveLeft { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView CarMoveRight { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HandBreaker { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Hong { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView PoliceSiren { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Radio { get; private set; }

		[field: Header("Helicopter COD")]
		[field: SerializeField]
		public ControlActionBinderView HelicopterUpCOD { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterDownCOD { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterLeftCOD { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterRightCOD { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterForwardCOD { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterBackwardCOD { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterFreeCameraCOD { get; private set; }

		[field: Header("Helicopter GTA")]
		[field: SerializeField]
		public ControlActionBinderView HelicopterUpGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterDownGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterLeftGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterRightGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterRotateLeftGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterRotateRightGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterForwardGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterBackwardGTA { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView HelicopterForwardGTAAlt { get; private set; }

		[field: Header("Other")]
		[field: SerializeField]
		public ControlActionBinderView Confirm { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Cancel { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OpenInventory { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView SplitOnDrop { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OpenMap { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Zoom { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView SideMenu { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OpenChat { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OpenBuff { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OpenCodex { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OpenMail { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView OpenVendorTree { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView ChatForward { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView ChatBack { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView BattleVoiceChat { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView GroupWindow { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView GuildWindow { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView GvgWindow { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView ConflictWindow { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView QuickMark { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView EmotionWheeel { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Emotion1 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Emotion2 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Emotion3 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Emotion4 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Emotion5 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView Emotion6 { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView FastInventoryMove { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView DeleteHold { get; private set; }

		[field: SerializeField]
		public ControlActionBinderView TransferHold { get; private set; }

		[field: Header("Interactions")]
		[field: SerializeField]
		public ControlActionBinderView Use { get; private set; }
	}
}
