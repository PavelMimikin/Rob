namespace Epic.OnlineServices.Friends
{
	internal static class OnRejectInviteCallbackInternalImplementation
	{
		private static OnRejectInviteCallbackInternal s_Delegate;

		public static OnRejectInviteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
		public static void EntryPoint(ref RejectInviteCallbackInfoInternal data)
		{
		}
	}
}
