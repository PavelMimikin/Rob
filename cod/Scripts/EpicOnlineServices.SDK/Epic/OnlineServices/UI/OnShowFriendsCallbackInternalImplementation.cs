namespace Epic.OnlineServices.UI
{
	internal static class OnShowFriendsCallbackInternalImplementation
	{
		private static OnShowFriendsCallbackInternal s_Delegate;

		public static OnShowFriendsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnShowFriendsCallbackInternal))]
		public static void EntryPoint(ref ShowFriendsCallbackInfoInternal data)
		{
		}
	}
}
