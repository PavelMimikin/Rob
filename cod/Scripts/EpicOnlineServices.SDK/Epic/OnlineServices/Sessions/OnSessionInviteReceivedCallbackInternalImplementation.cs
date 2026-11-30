namespace Epic.OnlineServices.Sessions
{
	internal static class OnSessionInviteReceivedCallbackInternalImplementation
	{
		private static OnSessionInviteReceivedCallbackInternal s_Delegate;

		public static OnSessionInviteReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSessionInviteReceivedCallbackInternal))]
		public static void EntryPoint(ref SessionInviteReceivedCallbackInfoInternal data)
		{
		}
	}
}
