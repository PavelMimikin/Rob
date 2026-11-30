namespace Epic.OnlineServices.Sessions
{
	internal static class OnSendInviteCallbackInternalImplementation
	{
		private static OnSendInviteCallbackInternal s_Delegate;

		public static OnSendInviteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
		public static void EntryPoint(ref SendInviteCallbackInfoInternal data)
		{
		}
	}
}
