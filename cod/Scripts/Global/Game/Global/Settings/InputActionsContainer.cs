using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.InputSystem;

namespace Game.Global.Settings
{
	public static class InputActionsContainer
	{
		public enum InputBattleActionsType
		{
			None = 0,
			ActiveBollard = 1,
			Aim = 2,
			Back = 3,
			BecomeRobber = 4,
			CarBurnout = 6,
			CarHandBrake = 7,
			CarHorn = 8,
			CarMove = 9,
			CarSkinZoomInOut = 10,
			Clan = 11,
			ClanShowdown = 12,
			Chat = 13,
			CheatUiVisual = 14,
			ClanEdit = 16,
			CloseLaptop = 17,
			ClosePartyManager = 18,
			Codex = 19,
			Crouch = 20,
			FastMoveInventory = 21,
			HelicopterDeltaMouse = 22,
			DropCargo = 23,
			Emotion = 24,
			ForceKnockoutEnd = 25,
			HelicopterPitchRollCod = 26,
			HelicopterPitchRollGTA = 27,
			HelicopterThrustCoD = 29,
			HelicopterThrustGTA = 30,
			HelicopterYawGTA = 31,
			HintNext = 32,
			HintPrev = 33,
			Inventory = 34,
			Jump = 35,
			Look = 36,
			Map = 39,
			MeleeAttack = 40,
			Move = 41,
			PartyManager = 42,
			PingMark = 43,
			PocketQuickSlot0 = 44,
			PocketQuickSlot1 = 45,
			PocketQuickSlot2 = 46,
			PocketQuickSlot3 = 47,
			PointerPosition = 48,
			PopupConfirm = 49,
			PopupDecline = 50,
			RadioNextStation = 52,
			ResetSettings = 53,
			Scroll = 54,
			SideMenu = 55,
			Siren = 56,
			Slot1 = 57,
			Slot2 = 58,
			Slot3 = 59,
			Slot4 = 60,
			Slot5 = 61,
			Slot6 = 62,
			Slot7 = 63,
			Slot8 = 64,
			SplitOnDrop = 65,
			Sprint = 66,
			Shot = 67,
			ShowCursor = 68,
			Submit = 69,
			Surrender = 70,
			SurrenderArresting = 71,
			SurrenderOrder = 72,
			UseHold = 73,
			ToggleSelectedItem = 75,
			TouchFirstPosition = 76,
			TouchSecondContactPress = 77,
			TouchSecondContactRelease = 78,
			TouchSecondPosition = 79,
			TurnAimMode = 80,
			Use = 82,
			WeaponReload = 83,
			WeaponQuickSlot0 = 84,
			WeaponQuickSlot1 = 85,
			ZoomIn = 86,
			ZoomOut = 87,
			HelicopterRMBCoD = 88,
			HelicopterRMBGTA = 89,
			OpenBuff = 90,
			MouseWheel = 91,
			RevokeAllBets = 92,
			Mail = 93,
			VendorTree = 94,
			OfferBribe = 95,
			DeleteHold = 96,
			TransferHold = 97
		}

		private static Dictionary<InputBattleActionsType, InputAction> _inputActionsMap;

		private static readonly HashSet<InputBattleActionsType> _ignoringInputActions;

		private static event Action OnInputActionsBindsChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static void SetupInputActions(InputActions inputActions)
		{
		}

		public static InputAction GetInputActionByType(InputBattleActionsType actionType)
		{
			return null;
		}

		public static bool IsValidActionType(InputBattleActionsType actionType)
		{
			return false;
		}

		public static void SubscribeBindingChangeEvent(Action action)
		{
		}

		public static void UnsubscribeBindingChangeEvent(Action action)
		{
		}

		public static void BindsChanged()
		{
		}
	}
}
