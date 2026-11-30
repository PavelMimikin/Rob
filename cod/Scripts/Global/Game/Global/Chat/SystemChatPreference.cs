using System;

namespace Game.Global.Chat
{
	[Flags]
	public enum SystemChatPreference
	{
		None = 0,
		Server = 1,
		Clan = 2,
		Party = 4,
		Battle = 8,
		All = -1
	}
}
