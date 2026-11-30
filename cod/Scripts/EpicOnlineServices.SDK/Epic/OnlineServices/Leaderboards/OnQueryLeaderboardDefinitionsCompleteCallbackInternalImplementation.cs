namespace Epic.OnlineServices.Leaderboards
{
	internal static class OnQueryLeaderboardDefinitionsCompleteCallbackInternalImplementation
	{
		private static OnQueryLeaderboardDefinitionsCompleteCallbackInternal s_Delegate;

		public static OnQueryLeaderboardDefinitionsCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryLeaderboardDefinitionsCompleteCallbackInternal))]
		public static void EntryPoint(ref OnQueryLeaderboardDefinitionsCompleteCallbackInfoInternal data)
		{
		}
	}
}
