namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnCustomInviteAcceptedCallbackInternalImplementation
	{
		private static OnCustomInviteAcceptedCallbackInternal s_Delegate;

		public static OnCustomInviteAcceptedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnCustomInviteAcceptedCallbackInternal))]
		public static void EntryPoint(ref OnCustomInviteAcceptedCallbackInfoInternal data)
		{
		}
	}
}
