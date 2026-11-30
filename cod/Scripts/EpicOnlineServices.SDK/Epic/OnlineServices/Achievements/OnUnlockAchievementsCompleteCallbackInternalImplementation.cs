namespace Epic.OnlineServices.Achievements
{
	internal static class OnUnlockAchievementsCompleteCallbackInternalImplementation
	{
		private static OnUnlockAchievementsCompleteCallbackInternal s_Delegate;

		public static OnUnlockAchievementsCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUnlockAchievementsCompleteCallbackInternal))]
		public static void EntryPoint(ref OnUnlockAchievementsCompleteCallbackInfoInternal data)
		{
		}
	}
}
