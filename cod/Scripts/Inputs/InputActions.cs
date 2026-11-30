using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class InputActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct UIActions
	{
		private InputActions m_Wrapper;

		public InputAction Navigate
		{
			get
			{
				return null;
			}
		}

		public InputAction Submit
		{
			get
			{
				return null;
			}
		}

		public InputAction SubmitHold
		{
			get
			{
				return null;
			}
		}

		public InputAction Cancel
		{
			get
			{
				return null;
			}
		}

		public InputAction Point
		{
			get
			{
				return null;
			}
		}

		public InputAction Click
		{
			get
			{
				return null;
			}
		}

		public InputAction ClickRelease
		{
			get
			{
				return null;
			}
		}

		public InputAction ScrollWheel
		{
			get
			{
				return null;
			}
		}

		public InputAction MiddleClick
		{
			get
			{
				return null;
			}
		}

		public InputAction RightClick
		{
			get
			{
				return null;
			}
		}

		public InputAction TrackedDevicePosition
		{
			get
			{
				return null;
			}
		}

		public InputAction TrackedDeviceOrientation
		{
			get
			{
				return null;
			}
		}

		public InputAction AnyKey
		{
			get
			{
				return null;
			}
		}

		public InputAction NextTab
		{
			get
			{
				return null;
			}
		}

		public InputAction ShiftModifier
		{
			get
			{
				return null;
			}
		}

		public InputAction AnyAction
		{
			get
			{
				return null;
			}
		}

		public InputAction Tap
		{
			get
			{
				return null;
			}
		}

		public InputAction ClientBuildInspector
		{
			get
			{
				return null;
			}
		}

		public bool enabled
		{
			get
			{
				return false;
			}
		}

		public UIActions(InputActions wrapper)
		{
			m_Wrapper = null;
		}

		public InputActionMap Get()
		{
			return null;
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public static implicit operator InputActionMap(UIActions set)
		{
			return null;
		}

		public void AddCallbacks(IUIActions instance)
		{
		}

		private void UnregisterCallbacks(IUIActions instance)
		{
		}

		public void RemoveCallbacks(IUIActions instance)
		{
		}

		public void SetCallbacks(IUIActions instance)
		{
		}
	}

	public struct BattleActions
	{
		private InputActions m_Wrapper;

		public InputAction Back
		{
			get
			{
				return null;
			}
		}

		public InputAction BecomeRobber
		{
			get
			{
				return null;
			}
		}

		public InputAction CarSkinZoomInOut
		{
			get
			{
				return null;
			}
		}

		public InputAction Clan
		{
			get
			{
				return null;
			}
		}

		public InputAction RevokeAllBets
		{
			get
			{
				return null;
			}
		}

		public InputAction ClanShowdown
		{
			get
			{
				return null;
			}
		}

		public InputAction Chat
		{
			get
			{
				return null;
			}
		}

		public InputAction VoiceChat
		{
			get
			{
				return null;
			}
		}

		public InputAction CheatUiVisual
		{
			get
			{
				return null;
			}
		}

		public InputAction ClanEdit
		{
			get
			{
				return null;
			}
		}

		public InputAction CloseLaptop
		{
			get
			{
				return null;
			}
		}

		public InputAction ClosePartyManager
		{
			get
			{
				return null;
			}
		}

		public InputAction Codex
		{
			get
			{
				return null;
			}
		}

		public InputAction OpenBuff
		{
			get
			{
				return null;
			}
		}

		public InputAction Mail
		{
			get
			{
				return null;
			}
		}

		public InputAction VendorTree
		{
			get
			{
				return null;
			}
		}

		public InputAction FastMoveInventory
		{
			get
			{
				return null;
			}
		}

		public InputAction Emotion
		{
			get
			{
				return null;
			}
		}

		public InputAction ForceKnockoutEnd
		{
			get
			{
				return null;
			}
		}

		public InputAction HintNext
		{
			get
			{
				return null;
			}
		}

		public InputAction HintPrev
		{
			get
			{
				return null;
			}
		}

		public InputAction Inventory
		{
			get
			{
				return null;
			}
		}

		public InputAction Look
		{
			get
			{
				return null;
			}
		}

		public InputAction Map
		{
			get
			{
				return null;
			}
		}

		public InputAction PartyManager
		{
			get
			{
				return null;
			}
		}

		public InputAction PointerPosition
		{
			get
			{
				return null;
			}
		}

		public InputAction PopupConfirm
		{
			get
			{
				return null;
			}
		}

		public InputAction PopupDecline
		{
			get
			{
				return null;
			}
		}

		public InputAction ResetSettings
		{
			get
			{
				return null;
			}
		}

		public InputAction Scroll
		{
			get
			{
				return null;
			}
		}

		public InputAction SideMenu
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot1
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot2
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot3
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot4
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot5
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot6
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot7
		{
			get
			{
				return null;
			}
		}

		public InputAction Slot8
		{
			get
			{
				return null;
			}
		}

		public InputAction SplitOnDrop
		{
			get
			{
				return null;
			}
		}

		public InputAction ShowCursor
		{
			get
			{
				return null;
			}
		}

		public InputAction Submit
		{
			get
			{
				return null;
			}
		}

		public InputAction OfferBribe
		{
			get
			{
				return null;
			}
		}

		public InputAction DeleteHold
		{
			get
			{
				return null;
			}
		}

		public InputAction TransferHold
		{
			get
			{
				return null;
			}
		}

		public InputAction SurrenderArresting
		{
			get
			{
				return null;
			}
		}

		public InputAction SurrenderOrder
		{
			get
			{
				return null;
			}
		}

		public InputAction TalkDown
		{
			get
			{
				return null;
			}
		}

		public InputAction TalkSkip
		{
			get
			{
				return null;
			}
		}

		public InputAction TalkUp
		{
			get
			{
				return null;
			}
		}

		public InputAction TouchFirstPosition
		{
			get
			{
				return null;
			}
		}

		public InputAction TouchSecondContactPress
		{
			get
			{
				return null;
			}
		}

		public InputAction TouchSecondContactRelease
		{
			get
			{
				return null;
			}
		}

		public InputAction TouchSecondPosition
		{
			get
			{
				return null;
			}
		}

		public InputAction UseHold
		{
			get
			{
				return null;
			}
		}

		public InputAction Use
		{
			get
			{
				return null;
			}
		}

		public InputAction ZoomIn
		{
			get
			{
				return null;
			}
		}

		public InputAction ZoomOut
		{
			get
			{
				return null;
			}
		}

		public bool enabled
		{
			get
			{
				return false;
			}
		}

		public BattleActions(InputActions wrapper)
		{
			m_Wrapper = null;
		}

		public InputActionMap Get()
		{
			return null;
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public static implicit operator InputActionMap(BattleActions set)
		{
			return null;
		}

		public void AddCallbacks(IBattleActions instance)
		{
		}

		private void UnregisterCallbacks(IBattleActions instance)
		{
		}

		public void RemoveCallbacks(IBattleActions instance)
		{
		}

		public void SetCallbacks(IBattleActions instance)
		{
		}
	}

	public struct ObserverActions
	{
		private InputActions m_Wrapper;

		public InputAction Move
		{
			get
			{
				return null;
			}
		}

		public InputAction Look
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveDown
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveUp
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveXZToggle
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveAcceleration
		{
			get
			{
				return null;
			}
		}

		public InputAction MouseVisibleToggle
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveSpeedUp
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveSpeedDown
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveAccelerationUp
		{
			get
			{
				return null;
			}
		}

		public InputAction MoveAccelerationDown
		{
			get
			{
				return null;
			}
		}

		public InputAction RotateSpeedUp
		{
			get
			{
				return null;
			}
		}

		public InputAction RotateSpeedDown
		{
			get
			{
				return null;
			}
		}

		public InputAction RotateAccelerationUp
		{
			get
			{
				return null;
			}
		}

		public InputAction RotateAccelerationDown
		{
			get
			{
				return null;
			}
		}

		public InputAction FovUp
		{
			get
			{
				return null;
			}
		}

		public InputAction FovDown
		{
			get
			{
				return null;
			}
		}

		public InputAction FovAccelerationUp
		{
			get
			{
				return null;
			}
		}

		public InputAction FovAccelerationDown
		{
			get
			{
				return null;
			}
		}

		public bool enabled
		{
			get
			{
				return false;
			}
		}

		public ObserverActions(InputActions wrapper)
		{
			m_Wrapper = null;
		}

		public InputActionMap Get()
		{
			return null;
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public static implicit operator InputActionMap(ObserverActions set)
		{
			return null;
		}

		public void AddCallbacks(IObserverActions instance)
		{
		}

		private void UnregisterCallbacks(IObserverActions instance)
		{
		}

		public void RemoveCallbacks(IObserverActions instance)
		{
		}

		public void SetCallbacks(IObserverActions instance)
		{
		}
	}

	public struct CharacterControlActions
	{
		private InputActions m_Wrapper;

		public InputAction ActiveBollard
		{
			get
			{
				return null;
			}
		}

		public InputAction Aim
		{
			get
			{
				return null;
			}
		}

		public InputAction CarBurnout
		{
			get
			{
				return null;
			}
		}

		public InputAction CarHandBrake
		{
			get
			{
				return null;
			}
		}

		public InputAction CarHorn
		{
			get
			{
				return null;
			}
		}

		public InputAction CarMove
		{
			get
			{
				return null;
			}
		}

		public InputAction Crouch
		{
			get
			{
				return null;
			}
		}

		public InputAction DropCargo
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterPitchRollCod
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterThrustCoD
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterPitchRollGTA
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterRMBCoD
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterThrustGTA
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterYawGTA
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterRMBGTA
		{
			get
			{
				return null;
			}
		}

		public InputAction HelicopterDeltaMouse
		{
			get
			{
				return null;
			}
		}

		public InputAction Jump
		{
			get
			{
				return null;
			}
		}

		public InputAction Move
		{
			get
			{
				return null;
			}
		}

		public InputAction MeleeAttack
		{
			get
			{
				return null;
			}
		}

		public InputAction PingMark
		{
			get
			{
				return null;
			}
		}

		public InputAction PocketQuickSlot0
		{
			get
			{
				return null;
			}
		}

		public InputAction PocketQuickSlot1
		{
			get
			{
				return null;
			}
		}

		public InputAction PocketQuickSlot2
		{
			get
			{
				return null;
			}
		}

		public InputAction PocketQuickSlot3
		{
			get
			{
				return null;
			}
		}

		public InputAction RadioNextStation
		{
			get
			{
				return null;
			}
		}

		public InputAction Siren
		{
			get
			{
				return null;
			}
		}

		public InputAction Sprint
		{
			get
			{
				return null;
			}
		}

		public InputAction Shot
		{
			get
			{
				return null;
			}
		}

		public InputAction Surrender
		{
			get
			{
				return null;
			}
		}

		public InputAction SwitchAimShoulder
		{
			get
			{
				return null;
			}
		}

		public InputAction TurnAimMode
		{
			get
			{
				return null;
			}
		}

		public InputAction WeaponReload
		{
			get
			{
				return null;
			}
		}

		public InputAction WeaponQuickSlot0
		{
			get
			{
				return null;
			}
		}

		public InputAction WeaponQuickSlot1
		{
			get
			{
				return null;
			}
		}

		public InputAction ToggleSelectedItem
		{
			get
			{
				return null;
			}
		}

		public InputAction NextItem
		{
			get
			{
				return null;
			}
		}

		public InputAction PrevItem
		{
			get
			{
				return null;
			}
		}

		public bool enabled
		{
			get
			{
				return false;
			}
		}

		public CharacterControlActions(InputActions wrapper)
		{
			m_Wrapper = null;
		}

		public InputActionMap Get()
		{
			return null;
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public static implicit operator InputActionMap(CharacterControlActions set)
		{
			return null;
		}

		public void AddCallbacks(ICharacterControlActions instance)
		{
		}

		private void UnregisterCallbacks(ICharacterControlActions instance)
		{
		}

		public void RemoveCallbacks(ICharacterControlActions instance)
		{
		}

		public void SetCallbacks(ICharacterControlActions instance)
		{
		}
	}

	public interface IUIActions
	{
		void OnNavigate(InputAction.CallbackContext context);

		void OnSubmit(InputAction.CallbackContext context);

		void OnSubmitHold(InputAction.CallbackContext context);

		void OnCancel(InputAction.CallbackContext context);

		void OnPoint(InputAction.CallbackContext context);

		void OnClick(InputAction.CallbackContext context);

		void OnClickRelease(InputAction.CallbackContext context);

		void OnScrollWheel(InputAction.CallbackContext context);

		void OnMiddleClick(InputAction.CallbackContext context);

		void OnRightClick(InputAction.CallbackContext context);

		void OnTrackedDevicePosition(InputAction.CallbackContext context);

		void OnTrackedDeviceOrientation(InputAction.CallbackContext context);

		void OnAnyKey(InputAction.CallbackContext context);

		void OnNextTab(InputAction.CallbackContext context);

		void OnShiftModifier(InputAction.CallbackContext context);

		void OnAnyAction(InputAction.CallbackContext context);

		void OnTap(InputAction.CallbackContext context);

		void OnClientBuildInspector(InputAction.CallbackContext context);
	}

	public interface IBattleActions
	{
		void OnBack(InputAction.CallbackContext context);

		void OnBecomeRobber(InputAction.CallbackContext context);

		void OnCarSkinZoomInOut(InputAction.CallbackContext context);

		void OnClan(InputAction.CallbackContext context);

		void OnRevokeAllBets(InputAction.CallbackContext context);

		void OnClanShowdown(InputAction.CallbackContext context);

		void OnChat(InputAction.CallbackContext context);

		void OnVoiceChat(InputAction.CallbackContext context);

		void OnCheatUiVisual(InputAction.CallbackContext context);

		void OnClanEdit(InputAction.CallbackContext context);

		void OnCloseLaptop(InputAction.CallbackContext context);

		void OnClosePartyManager(InputAction.CallbackContext context);

		void OnCodex(InputAction.CallbackContext context);

		void OnOpenBuff(InputAction.CallbackContext context);

		void OnMail(InputAction.CallbackContext context);

		void OnVendorTree(InputAction.CallbackContext context);

		void OnFastMoveInventory(InputAction.CallbackContext context);

		void OnEmotion(InputAction.CallbackContext context);

		void OnForceKnockoutEnd(InputAction.CallbackContext context);

		void OnHintNext(InputAction.CallbackContext context);

		void OnHintPrev(InputAction.CallbackContext context);

		void OnInventory(InputAction.CallbackContext context);

		void OnLook(InputAction.CallbackContext context);

		void OnMap(InputAction.CallbackContext context);

		void OnPartyManager(InputAction.CallbackContext context);

		void OnPointerPosition(InputAction.CallbackContext context);

		void OnPopupConfirm(InputAction.CallbackContext context);

		void OnPopupDecline(InputAction.CallbackContext context);

		void OnResetSettings(InputAction.CallbackContext context);

		void OnScroll(InputAction.CallbackContext context);

		void OnSideMenu(InputAction.CallbackContext context);

		void OnSlot1(InputAction.CallbackContext context);

		void OnSlot2(InputAction.CallbackContext context);

		void OnSlot3(InputAction.CallbackContext context);

		void OnSlot4(InputAction.CallbackContext context);

		void OnSlot5(InputAction.CallbackContext context);

		void OnSlot6(InputAction.CallbackContext context);

		void OnSlot7(InputAction.CallbackContext context);

		void OnSlot8(InputAction.CallbackContext context);

		void OnSplitOnDrop(InputAction.CallbackContext context);

		void OnShowCursor(InputAction.CallbackContext context);

		void OnSubmit(InputAction.CallbackContext context);

		void OnOfferBribe(InputAction.CallbackContext context);

		void OnDeleteHold(InputAction.CallbackContext context);

		void OnTransferHold(InputAction.CallbackContext context);

		void OnSurrenderArresting(InputAction.CallbackContext context);

		void OnSurrenderOrder(InputAction.CallbackContext context);

		void OnTalkDown(InputAction.CallbackContext context);

		void OnTalkSkip(InputAction.CallbackContext context);

		void OnTalkUp(InputAction.CallbackContext context);

		void OnTouchFirstPosition(InputAction.CallbackContext context);

		void OnTouchSecondContactPress(InputAction.CallbackContext context);

		void OnTouchSecondContactRelease(InputAction.CallbackContext context);

		void OnTouchSecondPosition(InputAction.CallbackContext context);

		void OnUseHold(InputAction.CallbackContext context);

		void OnUse(InputAction.CallbackContext context);

		void OnZoomIn(InputAction.CallbackContext context);

		void OnZoomOut(InputAction.CallbackContext context);
	}

	public interface IObserverActions
	{
		void OnMove(InputAction.CallbackContext context);

		void OnLook(InputAction.CallbackContext context);

		void OnMoveDown(InputAction.CallbackContext context);

		void OnMoveUp(InputAction.CallbackContext context);

		void OnMoveXZToggle(InputAction.CallbackContext context);

		void OnMoveAcceleration(InputAction.CallbackContext context);

		void OnMouseVisibleToggle(InputAction.CallbackContext context);

		void OnMoveSpeedUp(InputAction.CallbackContext context);

		void OnMoveSpeedDown(InputAction.CallbackContext context);

		void OnMoveAccelerationUp(InputAction.CallbackContext context);

		void OnMoveAccelerationDown(InputAction.CallbackContext context);

		void OnRotateSpeedUp(InputAction.CallbackContext context);

		void OnRotateSpeedDown(InputAction.CallbackContext context);

		void OnRotateAccelerationUp(InputAction.CallbackContext context);

		void OnRotateAccelerationDown(InputAction.CallbackContext context);

		void OnFovUp(InputAction.CallbackContext context);

		void OnFovDown(InputAction.CallbackContext context);

		void OnFovAccelerationUp(InputAction.CallbackContext context);

		void OnFovAccelerationDown(InputAction.CallbackContext context);
	}

	public interface ICharacterControlActions
	{
		void OnActiveBollard(InputAction.CallbackContext context);

		void OnAim(InputAction.CallbackContext context);

		void OnCarBurnout(InputAction.CallbackContext context);

		void OnCarHandBrake(InputAction.CallbackContext context);

		void OnCarHorn(InputAction.CallbackContext context);

		void OnCarMove(InputAction.CallbackContext context);

		void OnCrouch(InputAction.CallbackContext context);

		void OnDropCargo(InputAction.CallbackContext context);

		void OnHelicopterPitchRollCod(InputAction.CallbackContext context);

		void OnHelicopterThrustCoD(InputAction.CallbackContext context);

		void OnHelicopterPitchRollGTA(InputAction.CallbackContext context);

		void OnHelicopterRMBCoD(InputAction.CallbackContext context);

		void OnHelicopterThrustGTA(InputAction.CallbackContext context);

		void OnHelicopterYawGTA(InputAction.CallbackContext context);

		void OnHelicopterRMBGTA(InputAction.CallbackContext context);

		void OnHelicopterDeltaMouse(InputAction.CallbackContext context);

		void OnJump(InputAction.CallbackContext context);

		void OnMove(InputAction.CallbackContext context);

		void OnMeleeAttack(InputAction.CallbackContext context);

		void OnPingMark(InputAction.CallbackContext context);

		void OnPocketQuickSlot0(InputAction.CallbackContext context);

		void OnPocketQuickSlot1(InputAction.CallbackContext context);

		void OnPocketQuickSlot2(InputAction.CallbackContext context);

		void OnPocketQuickSlot3(InputAction.CallbackContext context);

		void OnRadioNextStation(InputAction.CallbackContext context);

		void OnSiren(InputAction.CallbackContext context);

		void OnSprint(InputAction.CallbackContext context);

		void OnShot(InputAction.CallbackContext context);

		void OnSurrender(InputAction.CallbackContext context);

		void OnSwitchAimShoulder(InputAction.CallbackContext context);

		void OnTurnAimMode(InputAction.CallbackContext context);

		void OnWeaponReload(InputAction.CallbackContext context);

		void OnWeaponQuickSlot0(InputAction.CallbackContext context);

		void OnWeaponQuickSlot1(InputAction.CallbackContext context);

		void OnToggleSelectedItem(InputAction.CallbackContext context);

		void OnNextItem(InputAction.CallbackContext context);

		void OnPrevItem(InputAction.CallbackContext context);
	}

	[CompilerGenerated]
	private readonly InputActionAsset _003Casset_003Ek__BackingField;

	private readonly InputActionMap m_UI;

	private List<IUIActions> m_UIActionsCallbackInterfaces;

	private readonly InputAction m_UI_Navigate;

	private readonly InputAction m_UI_Submit;

	private readonly InputAction m_UI_SubmitHold;

	private readonly InputAction m_UI_Cancel;

	private readonly InputAction m_UI_Point;

	private readonly InputAction m_UI_Click;

	private readonly InputAction m_UI_ClickRelease;

	private readonly InputAction m_UI_ScrollWheel;

	private readonly InputAction m_UI_MiddleClick;

	private readonly InputAction m_UI_RightClick;

	private readonly InputAction m_UI_TrackedDevicePosition;

	private readonly InputAction m_UI_TrackedDeviceOrientation;

	private readonly InputAction m_UI_AnyKey;

	private readonly InputAction m_UI_NextTab;

	private readonly InputAction m_UI_ShiftModifier;

	private readonly InputAction m_UI_AnyAction;

	private readonly InputAction m_UI_Tap;

	private readonly InputAction m_UI_ClientBuildInspector;

	private readonly InputActionMap m_Battle;

	private List<IBattleActions> m_BattleActionsCallbackInterfaces;

	private readonly InputAction m_Battle_Back;

	private readonly InputAction m_Battle_BecomeRobber;

	private readonly InputAction m_Battle_CarSkinZoomInOut;

	private readonly InputAction m_Battle_Clan;

	private readonly InputAction m_Battle_RevokeAllBets;

	private readonly InputAction m_Battle_ClanShowdown;

	private readonly InputAction m_Battle_Chat;

	private readonly InputAction m_Battle_VoiceChat;

	private readonly InputAction m_Battle_CheatUiVisual;

	private readonly InputAction m_Battle_ClanEdit;

	private readonly InputAction m_Battle_CloseLaptop;

	private readonly InputAction m_Battle_ClosePartyManager;

	private readonly InputAction m_Battle_Codex;

	private readonly InputAction m_Battle_OpenBuff;

	private readonly InputAction m_Battle_Mail;

	private readonly InputAction m_Battle_VendorTree;

	private readonly InputAction m_Battle_FastMoveInventory;

	private readonly InputAction m_Battle_Emotion;

	private readonly InputAction m_Battle_ForceKnockoutEnd;

	private readonly InputAction m_Battle_HintNext;

	private readonly InputAction m_Battle_HintPrev;

	private readonly InputAction m_Battle_Inventory;

	private readonly InputAction m_Battle_Look;

	private readonly InputAction m_Battle_Map;

	private readonly InputAction m_Battle_PartyManager;

	private readonly InputAction m_Battle_PointerPosition;

	private readonly InputAction m_Battle_PopupConfirm;

	private readonly InputAction m_Battle_PopupDecline;

	private readonly InputAction m_Battle_ResetSettings;

	private readonly InputAction m_Battle_Scroll;

	private readonly InputAction m_Battle_SideMenu;

	private readonly InputAction m_Battle_Slot1;

	private readonly InputAction m_Battle_Slot2;

	private readonly InputAction m_Battle_Slot3;

	private readonly InputAction m_Battle_Slot4;

	private readonly InputAction m_Battle_Slot5;

	private readonly InputAction m_Battle_Slot6;

	private readonly InputAction m_Battle_Slot7;

	private readonly InputAction m_Battle_Slot8;

	private readonly InputAction m_Battle_SplitOnDrop;

	private readonly InputAction m_Battle_ShowCursor;

	private readonly InputAction m_Battle_Submit;

	private readonly InputAction m_Battle_OfferBribe;

	private readonly InputAction m_Battle_DeleteHold;

	private readonly InputAction m_Battle_TransferHold;

	private readonly InputAction m_Battle_SurrenderArresting;

	private readonly InputAction m_Battle_SurrenderOrder;

	private readonly InputAction m_Battle_TalkDown;

	private readonly InputAction m_Battle_TalkSkip;

	private readonly InputAction m_Battle_TalkUp;

	private readonly InputAction m_Battle_TouchFirstPosition;

	private readonly InputAction m_Battle_TouchSecondContactPress;

	private readonly InputAction m_Battle_TouchSecondContactRelease;

	private readonly InputAction m_Battle_TouchSecondPosition;

	private readonly InputAction m_Battle_UseHold;

	private readonly InputAction m_Battle_Use;

	private readonly InputAction m_Battle_ZoomIn;

	private readonly InputAction m_Battle_ZoomOut;

	private readonly InputActionMap m_Observer;

	private List<IObserverActions> m_ObserverActionsCallbackInterfaces;

	private readonly InputAction m_Observer_Move;

	private readonly InputAction m_Observer_Look;

	private readonly InputAction m_Observer_MoveDown;

	private readonly InputAction m_Observer_MoveUp;

	private readonly InputAction m_Observer_MoveXZToggle;

	private readonly InputAction m_Observer_MoveAcceleration;

	private readonly InputAction m_Observer_MouseVisibleToggle;

	private readonly InputAction m_Observer_MoveSpeedUp;

	private readonly InputAction m_Observer_MoveSpeedDown;

	private readonly InputAction m_Observer_MoveAccelerationUp;

	private readonly InputAction m_Observer_MoveAccelerationDown;

	private readonly InputAction m_Observer_RotateSpeedUp;

	private readonly InputAction m_Observer_RotateSpeedDown;

	private readonly InputAction m_Observer_RotateAccelerationUp;

	private readonly InputAction m_Observer_RotateAccelerationDown;

	private readonly InputAction m_Observer_FovUp;

	private readonly InputAction m_Observer_FovDown;

	private readonly InputAction m_Observer_FovAccelerationUp;

	private readonly InputAction m_Observer_FovAccelerationDown;

	private readonly InputActionMap m_CharacterControl;

	private List<ICharacterControlActions> m_CharacterControlActionsCallbackInterfaces;

	private readonly InputAction m_CharacterControl_ActiveBollard;

	private readonly InputAction m_CharacterControl_Aim;

	private readonly InputAction m_CharacterControl_CarBurnout;

	private readonly InputAction m_CharacterControl_CarHandBrake;

	private readonly InputAction m_CharacterControl_CarHorn;

	private readonly InputAction m_CharacterControl_CarMove;

	private readonly InputAction m_CharacterControl_Crouch;

	private readonly InputAction m_CharacterControl_DropCargo;

	private readonly InputAction m_CharacterControl_HelicopterPitchRollCod;

	private readonly InputAction m_CharacterControl_HelicopterThrustCoD;

	private readonly InputAction m_CharacterControl_HelicopterPitchRollGTA;

	private readonly InputAction m_CharacterControl_HelicopterRMBCoD;

	private readonly InputAction m_CharacterControl_HelicopterThrustGTA;

	private readonly InputAction m_CharacterControl_HelicopterYawGTA;

	private readonly InputAction m_CharacterControl_HelicopterRMBGTA;

	private readonly InputAction m_CharacterControl_HelicopterDeltaMouse;

	private readonly InputAction m_CharacterControl_Jump;

	private readonly InputAction m_CharacterControl_Move;

	private readonly InputAction m_CharacterControl_MeleeAttack;

	private readonly InputAction m_CharacterControl_PingMark;

	private readonly InputAction m_CharacterControl_PocketQuickSlot0;

	private readonly InputAction m_CharacterControl_PocketQuickSlot1;

	private readonly InputAction m_CharacterControl_PocketQuickSlot2;

	private readonly InputAction m_CharacterControl_PocketQuickSlot3;

	private readonly InputAction m_CharacterControl_RadioNextStation;

	private readonly InputAction m_CharacterControl_Siren;

	private readonly InputAction m_CharacterControl_Sprint;

	private readonly InputAction m_CharacterControl_Shot;

	private readonly InputAction m_CharacterControl_Surrender;

	private readonly InputAction m_CharacterControl_SwitchAimShoulder;

	private readonly InputAction m_CharacterControl_TurnAimMode;

	private readonly InputAction m_CharacterControl_WeaponReload;

	private readonly InputAction m_CharacterControl_WeaponQuickSlot0;

	private readonly InputAction m_CharacterControl_WeaponQuickSlot1;

	private readonly InputAction m_CharacterControl_ToggleSelectedItem;

	private readonly InputAction m_CharacterControl_NextItem;

	private readonly InputAction m_CharacterControl_PrevItem;

	private int m_KeyboardMouseSchemeIndex;

	private int m_TouchSchemeIndex;

	private int m_EditorTouchSchemeIndex;

	public InputActionAsset asset
	{
		[CompilerGenerated]
		get
		{
			return _003Casset_003Ek__BackingField;
		}
	}

	public InputBinding? bindingMask
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes
	{
		get
		{
			return default(ReadOnlyArray<InputControlScheme>);
		}
	}

	public IEnumerable<InputBinding> bindings
	{
		get
		{
			return null;
		}
	}

	public UIActions UI
	{
		get
		{
			return default(UIActions);
		}
	}

	public BattleActions Battle
	{
		get
		{
			return default(BattleActions);
		}
	}

	public ObserverActions Observer
	{
		get
		{
			return default(ObserverActions);
		}
	}

	public CharacterControlActions CharacterControl
	{
		get
		{
			return default(CharacterControlActions);
		}
	}

	public InputControlScheme KeyboardMouseScheme
	{
		get
		{
			return default(InputControlScheme);
		}
	}

	public InputControlScheme TouchScheme
	{
		get
		{
			return default(InputControlScheme);
		}
	}

	public InputControlScheme EditorTouchScheme
	{
		get
		{
			return default(InputControlScheme);
		}
	}

	~InputActions()
	{
	}

	public void Dispose()
	{
	}

	public bool Contains(InputAction action)
	{
		return false;
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Enable()
	{
	}

	public void Disable()
	{
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return null;
	}

	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		action = null;
		return 0;
	}
}
