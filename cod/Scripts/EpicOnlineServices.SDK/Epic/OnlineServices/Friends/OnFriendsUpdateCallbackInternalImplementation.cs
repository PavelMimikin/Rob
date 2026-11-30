namespace Epic.OnlineServices.Friends
{
	internal static class OnFriendsUpdateCallbackInternalImplementation
	{
		private static OnFriendsUpdateCallbackInternal s_Delegate;

		public static OnFriendsUpdateCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnFriendsUpdateCallbackInternal))]
		public static void EntryPoint(ref OnFriendsUpdateInfoInternal data)
		{
		}
	}
}
