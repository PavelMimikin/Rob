namespace Game.Battle.Ui.CloseRoom;

public static class CloseRoomHelper
{
	public readonly struct CloseRoomTimer(long deltaTime, long delay, bool isPersonalDisconnect)
	{
		public readonly long DeltaTime = 0L;

		public readonly long Delay = 0L;

		public readonly bool IsPersonalDisconnect = false;

		public bool IsClosingSoon => false;
	}

	public static CloseRoomTimer GetTimer(BattleModel battleModel)
	{
		return default;
	}

	public static bool IsClosingSoon(BattleModel battleModel)
	{
		return false;
	}
}
