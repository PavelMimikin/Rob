namespace Epic.OnlineServices.Leaderboards
{
	internal static class OnQueryLeaderboardUserScoresCompleteCallbackInternalImplementation
	{
		private static OnQueryLeaderboardUserScoresCompleteCallbackInternal s_Delegate;

		public static OnQueryLeaderboardUserScoresCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryLeaderboardUserScoresCompleteCallbackInternal))]
		public static void EntryPoint(ref OnQueryLeaderboardUserScoresCompleteCallbackInfoInternal data)
		{
		}
	}
}
