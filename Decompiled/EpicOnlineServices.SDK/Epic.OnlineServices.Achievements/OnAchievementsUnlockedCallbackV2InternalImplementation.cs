namespace Epic.OnlineServices.Achievements;

internal static class OnAchievementsUnlockedCallbackV2InternalImplementation
{
	private static OnAchievementsUnlockedCallbackV2Internal s_Delegate;

	public static OnAchievementsUnlockedCallbackV2Internal Delegate => null;

	[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackV2Internal))]
	public static void EntryPoint(ref OnAchievementsUnlockedCallbackV2InfoInternal data)
	{
	}
}
