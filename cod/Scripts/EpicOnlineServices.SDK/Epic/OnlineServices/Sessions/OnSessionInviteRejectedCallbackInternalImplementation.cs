namespace Epic.OnlineServices.Sessions
{
	internal static class OnSessionInviteRejectedCallbackInternalImplementation
	{
		private static OnSessionInviteRejectedCallbackInternal s_Delegate;

		public static OnSessionInviteRejectedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSessionInviteRejectedCallbackInternal))]
		public static void EntryPoint(ref SessionInviteRejectedCallbackInfoInternal data)
		{
		}
	}
}
