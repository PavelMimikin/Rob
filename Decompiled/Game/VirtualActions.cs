using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;

[InputControlLayout]
public class VirtualActions : InputDevice
{
	[InputControl]
	public ButtonControl Codex { get; private set; }

	[InputControl]
	public ButtonControl OpenBuff { get; private set; }

	[InputControl]
	public ButtonControl Mail { get; private set; }

	[InputControl]
	public ButtonControl VendorTree { get; private set; }

	[InputControl]
	public ButtonControl Inventory { get; private set; }

	[InputControl]
	public ButtonControl Bollard { get; private set; }

	[InputControl]
	public ButtonControl Builder { get; private set; }

	[InputControl]
	public ButtonControl Back { get; private set; }

	[InputControl]
	public ButtonControl TakeAll { get; private set; }

	[InputControl]
	public ButtonControl ZoomIn { get; private set; }

	[InputControl]
	public ButtonControl ZoomOut { get; private set; }

	[InputControl]
	public ButtonControl RadioNextStation { get; private set; }

	[InputControl]
	public ButtonControl PopupConfirm { get; private set; }

	[InputControl]
	public ButtonControl PopupDecline { get; private set; }

	[InputControl]
	public ButtonControl WeaponQuickSlot0 { get; private set; }

	[InputControl]
	public ButtonControl WeaponQuickSlot1 { get; private set; }

	[InputControl]
	public ButtonControl PocketQuickSlot0 { get; private set; }

	[InputControl]
	public ButtonControl PocketQuickSlot1 { get; private set; }

	[InputControl]
	public ButtonControl PocketQuickSlot2 { get; private set; }

	[InputControl]
	public ButtonControl PocketQuickSlot3 { get; private set; }

	[InputControl]
	public ButtonControl Crouch { get; private set; }

	[InputControl]
	public ButtonControl Jump { get; private set; }

	[InputControl]
	public ButtonControl Rotation { get; private set; }

	[InputControl]
	public ButtonControl Emotion { get; private set; }

	[InputControl]
	public ButtonControl MeleeAttack { get; private set; }

	[InputControl]
	public ButtonControl DropCargo { get; private set; }

	[InputControl]
	public ButtonControl WeaponReload { get; private set; }

	[InputControl]
	public ButtonControl ClanBattle { get; private set; }

	[InputControl]
	public ButtonControl ClanShowdown { get; private set; }

	[InputControl]
	public ButtonControl ClanEdit { get; private set; }

	[InputControl]
	public ButtonControl ClosePartyManager { get; private set; }

	[InputControl]
	public ButtonControl ResetSettings { get; private set; }

	[InputControl]
	public ButtonControl ProgressOkButton { get; private set; }

	[InputControl]
	public ButtonControl TurnAimMode { get; private set; }

	[InputControl]
	public ButtonControl SwitchAimShoulder { get; private set; }

	[InputControl]
	public ButtonControl Chat { get; private set; }

	[InputControl]
	public ButtonControl Submit { get; private set; }

	[InputControl]
	public ButtonControl BattleVoiceChat { get; private set; }

	[InputControl]
	public ButtonControl OfferBribe { get; private set; }

	[InputControl]
	public ButtonControl Slot1 { get; private set; }

	[InputControl]
	public ButtonControl Slot2 { get; private set; }

	[InputControl]
	public ButtonControl Slot3 { get; private set; }

	[InputControl]
	public ButtonControl Slot4 { get; private set; }

	[InputControl]
	public ButtonControl Slot5 { get; private set; }

	[InputControl]
	public ButtonControl Slot6 { get; private set; }

	[InputControl]
	public ButtonControl Slot7 { get; private set; }

	[InputControl]
	public ButtonControl Slot8 { get; private set; }

	[InputControl]
	public ButtonControl Empty { get; private set; }

	static VirtualActions()
	{
	}

	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	private static void InitializeInPlayer()
	{
	}

	protected override void FinishSetup()
	{
	}
}
