namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnSendCustomNativeInviteRequestedCallbackInternalImplementation
	{
		private static OnSendCustomNativeInviteRequestedCallbackInternal s_Delegate;

		public static OnSendCustomNativeInviteRequestedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSendCustomNativeInviteRequestedCallbackInternal))]
		public static void EntryPoint(ref SendCustomNativeInviteRequestedCallbackInfoInternal data)
		{
		}
	}
}
