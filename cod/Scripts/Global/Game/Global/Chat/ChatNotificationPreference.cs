using System;

namespace Game.Global.Chat
{
	[Flags]
	public enum ChatNotificationPreference
	{
		None = 0,
		Hud = 1,
		Sound = 2
	}
}
