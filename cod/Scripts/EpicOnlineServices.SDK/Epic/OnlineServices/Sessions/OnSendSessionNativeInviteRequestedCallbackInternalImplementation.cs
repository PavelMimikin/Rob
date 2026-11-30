namespace Epic.OnlineServices.Sessions
{
	internal static class OnSendSessionNativeInviteRequestedCallbackInternalImplementation
	{
		private static OnSendSessionNativeInviteRequestedCallbackInternal s_Delegate;

		public static OnSendSessionNativeInviteRequestedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSendSessionNativeInviteRequestedCallbackInternal))]
		public static void EntryPoint(ref SendSessionNativeInviteRequestedCallbackInfoInternal data)
		{
		}
	}
}
