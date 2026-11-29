namespace Epic.OnlineServices.Achievements;

internal static class OnAchievementsUnlockedCallbackInternalImplementation
{
	private static OnAchievementsUnlockedCallbackInternal s_Delegate;

	public static OnAchievementsUnlockedCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackInternal))]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackInfoInternal data)
	{
	}
}
