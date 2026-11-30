namespace Epic.OnlineServices.Friends
{
	internal static class OnQueryFriendsCallbackInternalImplementation
	{
		private static OnQueryFriendsCallbackInternal s_Delegate;

		public static OnQueryFriendsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryFriendsCallbackInternal))]
		public static void EntryPoint(ref QueryFriendsCallbackInfoInternal data)
		{
		}
	}
}
