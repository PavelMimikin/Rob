namespace Epic.OnlineServices.Leaderboards;

internal static class OnQueryLeaderboardRanksCompleteCallbackInternalImplementation
{
	private static OnQueryLeaderboardRanksCompleteCallbackInternal s_Delegate;

	public static OnQueryLeaderboardRanksCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryLeaderboardRanksCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryLeaderboardRanksCompleteCallbackInfoInternal data)
	{
	}
}
