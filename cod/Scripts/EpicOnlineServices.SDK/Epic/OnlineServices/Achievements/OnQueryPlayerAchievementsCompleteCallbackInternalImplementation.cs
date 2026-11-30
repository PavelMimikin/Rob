namespace Epic.OnlineServices.Achievements
{
	internal static class OnQueryPlayerAchievementsCompleteCallbackInternalImplementation
	{
		private static OnQueryPlayerAchievementsCompleteCallbackInternal s_Delegate;

		public static OnQueryPlayerAchievementsCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryPlayerAchievementsCompleteCallbackInternal))]
		public static void EntryPoint(ref OnQueryPlayerAchievementsCompleteCallbackInfoInternal data)
		{
		}
	}
}
