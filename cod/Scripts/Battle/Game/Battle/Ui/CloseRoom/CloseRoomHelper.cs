using System.Runtime.CompilerServices;

namespace Game.Battle.Ui.CloseRoom
{
	public static class CloseRoomHelper
	{
		[IsReadOnly]
		public struct CloseRoomTimer
		{
			public readonly long DeltaTime;

			public readonly long Delay;

			public readonly bool IsPersonalDisconnect;

			public bool IsClosingSoon
			{
				get
				{
					return false;
				}
			}

			public CloseRoomTimer(long deltaTime, long delay, bool isPersonalDisconnect)
			{
				DeltaTime = 0L;
				Delay = 0L;
				IsPersonalDisconnect = false;
			}
		}

		public static CloseRoomTimer GetTimer(BattleModel battleModel)
		{
			return default(CloseRoomTimer);
		}

		public static bool IsClosingSoon(BattleModel battleModel)
		{
			return false;
		}
	}
}
