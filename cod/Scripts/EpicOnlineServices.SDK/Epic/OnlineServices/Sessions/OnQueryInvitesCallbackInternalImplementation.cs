namespace Epic.OnlineServices.Sessions
{
	internal static class OnQueryInvitesCallbackInternalImplementation
	{
		private static OnQueryInvitesCallbackInternal s_Delegate;

		public static OnQueryInvitesCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryInvitesCallbackInternal))]
		public static void EntryPoint(ref QueryInvitesCallbackInfoInternal data)
		{
		}
	}
}
