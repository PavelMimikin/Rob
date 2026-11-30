namespace Epic.OnlineServices.Lobby
{
	internal static class OnSendLobbyNativeInviteRequestedCallbackInternalImplementation
	{
		private static OnSendLobbyNativeInviteRequestedCallbackInternal s_Delegate;

		public static OnSendLobbyNativeInviteRequestedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSendLobbyNativeInviteRequestedCallbackInternal))]
		public static void EntryPoint(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data)
		{
		}
	}
}
