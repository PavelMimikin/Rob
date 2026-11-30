using System;

namespace Game.Global.Chat
{
	[Flags]
	public enum ChatMessageComposition
	{
		None = 0,
		Author = 1,
		Time = 2,
		All = -1
	}
}
