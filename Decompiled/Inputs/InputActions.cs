using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class InputActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct UIActions(InputActions wrapper)
	{
		private InputActions m_Wrapper = null;

		public InputAction Navigate => null;

		public InputAction Submit => null;

		public InputAction SubmitHold => null;

		public InputAction Cancel => null;

		public InputAction Point => null;

		public InputAction Click => null;

		public InputAction ClickRelease => null;

		public InputAction ScrollWheel => null;

		public InputAction MiddleClick => null;

		public InputAction RightClick => null;

		public InputAction TrackedDevicePosition => null;

		public InputAction TrackedDeviceOrientation => null;

		public InputAction AnyKey => null;

		public InputAction NextTab => null;

		public InputAction ShiftModifier => null;

		public InputAction AnyAction => null;

		public InputAction Tap => null;

		public InputAction ClientBuildInspector => null;

		public bool enabled => false;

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

	public struct BattleActions(InputActions wrapper)
	{
		private InputActions m_Wrapper = null;

		public InputAction Back => null;

		public InputAction BecomeRobber => null;

		public InputAction CarSkinZoomInOut => null;

		public InputAction Clan => null;

		public InputAction RevokeAllBets => null;

		public InputAction ClanShowdown => null;

		public InputAction Chat => null;

		public InputAction VoiceChat => null;

		public InputAction CheatUiVisual => null;

		public InputAction ClanEdit => null;

		public InputAction CloseLaptop => null;

		public InputAction ClosePartyManager => null;

		public InputAction Codex => null;

		public InputAction OpenBuff => null;

		public InputAction Mail => null;

		public InputAction VendorTree => null;

		public InputAction FastMoveInventory => null;

		public InputAction Emotion => null;

		public InputAction ForceKnockoutEnd => null;

		public InputAction HintNext => null;

		public InputAction HintPrev => null;

		public InputAction Inventory => null;

		public InputAction Look => null;

		public InputAction Map => null;

		public InputAction PartyManager => null;

		public InputAction PointerPosition => null;

		public InputAction PopupConfirm => null;

		public InputAction PopupDecline => null;

		public InputAction ResetSettings => null;

		public InputAction Scroll => null;

		public InputAction SideMenu => null;

		public InputAction Slot1 => null;

		public InputAction Slot2 => null;

		public InputAction Slot3 => null;

		public InputAction Slot4 => null;

		public InputAction Slot5 => null;

		public InputAction Slot6 => null;

		public InputAction Slot7 => null;

		public InputAction Slot8 => null;

		public InputAction SplitOnDrop => null;

		public InputAction ShowCursor => null;

		public InputAction Submit => null;

		public InputAction OfferBribe => null;

		public InputAction DeleteHold => null;

		public InputAction TransferHold => null;

		public InputAction SurrenderArresting => null;

		public InputAction SurrenderOrder => null;

		public InputAction TalkDown => null;

		public InputAction TalkSkip => null;

		public InputAction TalkUp => null;

		public InputAction TouchFirstPosition => null;

		public InputAction TouchSecondContactPress => null;

		public InputAction TouchSecondContactRelease => null;

		public InputAction TouchSecondPosition => null;

		public InputAction UseHold => null;

		public InputAction Use => null;

		public InputAction ZoomIn => null;

		public InputAction ZoomOut => null;

		public bool enabled => false;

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

	public struct ObserverActions(InputActions wrapper)
	{
		private InputActions m_Wrapper = null;

		public InputAction Move => null;

		public InputAction Look => null;

		public InputAction MoveDown => null;

		public InputAction MoveUp => null;

		public InputAction MoveXZToggle => null;

		public InputAction MoveAcceleration => null;

		public InputAction MouseVisibleToggle => null;

		public InputAction MoveSpeedUp => null;

		public InputAction MoveSpeedDown => null;

		public InputAction MoveAccelerationUp => null;

		public InputAction MoveAccelerationDown => null;

		public InputAction RotateSpeedUp => null;

		public InputAction RotateSpeedDown => null;

		public InputAction RotateAccelerationUp => null;

		public InputAction RotateAccelerationDown => null;

		public InputAction FovUp => null;

		public InputAction FovDown => null;

		public InputAction FovAccelerationUp => null;

		public InputAction FovAccelerationDown => null;

		public bool enabled => false;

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

	public struct CharacterControlActions(InputActions wrapper)
	{
		private InputActions m_Wrapper = null;

		public InputAction ActiveBollard => null;

		public InputAction Aim => null;

		public InputAction CarBurnout => null;

		public InputAction CarHandBrake => null;

		public InputAction CarHorn => null;

		public InputAction CarMove => null;

		public InputAction Crouch => null;

		public InputAction DropCargo => null;

		public InputAction HelicopterPitchRollCod => null;

		public InputAction HelicopterThrustCoD => null;

		public InputAction HelicopterPitchRollGTA => null;

		public InputAction HelicopterRMBCoD => null;

		public InputAction HelicopterThrustGTA => null;

		public InputAction HelicopterYawGTA => null;

		public InputAction HelicopterRMBGTA => null;

		public InputAction HelicopterDeltaMouse => null;

		public InputAction Jump => null;

		public InputAction Move => null;

		public InputAction MeleeAttack => null;

		public InputAction PingMark => null;

		public InputAction PocketQuickSlot0 => null;

		public InputAction PocketQuickSlot1 => null;

		public InputAction PocketQuickSlot2 => null;

		public InputAction PocketQuickSlot3 => null;

		public InputAction RadioNextStation => null;

		public InputAction Siren => null;

		public InputAction Sprint => null;

		public InputAction Shot => null;

		public InputAction Surrender => null;

		public InputAction SwitchAimShoulder => null;

		public InputAction TurnAimMode => null;

		public InputAction WeaponReload => null;

		public InputAction WeaponQuickSlot0 => null;

		public InputAction WeaponQuickSlot1 => null;

		public InputAction ToggleSelectedItem => null;

		public InputAction NextItem => null;

		public InputAction PrevItem => null;

		public bool enabled => false;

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

	public InputActionAsset asset { get; }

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

	public ReadOnlyArray<InputControlScheme> controlSchemes => default;

	public IEnumerable<InputBinding> bindings => null;

	public UIActions UI => default;

	public BattleActions Battle => default;

	public ObserverActions Observer => default;

	public CharacterControlActions CharacterControl => default;

	public InputControlScheme KeyboardMouseScheme => default;

	public InputControlScheme TouchScheme => default;

	public InputControlScheme EditorTouchScheme => default;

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
