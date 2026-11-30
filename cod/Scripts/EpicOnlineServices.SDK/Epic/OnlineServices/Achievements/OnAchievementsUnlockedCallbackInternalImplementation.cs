namespace Epic.OnlineServices.Achievements
{
	internal static class OnAchievementsUnlockedCallbackInternalImplementation
	{
		private static OnAchievementsUnlockedCallbackInternal s_Delegate;

		public static OnAchievementsUnlockedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnAchievementsUnlockedCallbackInternal))]
		public static void EntryPoint(ref OnAchievementsUnlockedCallbackInfoInternal data)
		{
		}
	}
}
