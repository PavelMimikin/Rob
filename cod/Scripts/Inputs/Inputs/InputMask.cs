using System;

namespace Inputs
{
	[Flags]
	public enum InputMask
	{
		MainAction = 1,
		MainLook = 2,
		Main = 3,
		Movement = 4,
		Back = 8,
		Interact = 0x10,
		Notification = 0x20,
		VoiceChat = 0x40,
		ModalScreen = 0x1F,
		FullScreen = 0x5F,
		All = -1
	}
}
