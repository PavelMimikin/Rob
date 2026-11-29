using System;

namespace Inputs;

[Flags]
public enum InputMask
{
	MainAction = 1,
	MainLook = 2,
	Main = MainAction | MainLook,
	Movement = 4,
	Back = 8,
	Interact = 0x10,
	Notification = 0x20,
	VoiceChat = 0x40,
	ModalScreen = Main | Movement | Back | Interact,
	FullScreen = ModalScreen | VoiceChat,
	All = -1
}
