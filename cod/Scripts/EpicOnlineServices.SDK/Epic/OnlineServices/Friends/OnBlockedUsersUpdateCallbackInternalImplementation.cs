namespace Epic.OnlineServices.Friends
{
	internal static class OnBlockedUsersUpdateCallbackInternalImplementation
	{
		private static OnBlockedUsersUpdateCallbackInternal s_Delegate;

		public static OnBlockedUsersUpdateCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnBlockedUsersUpdateCallbackInternal))]
		public static void EntryPoint(ref OnBlockedUsersUpdateInfoInternal data)
		{
		}
	}
}
