namespace Epic.OnlineServices.Lobby
{
	internal static class OnLobbyInviteAcceptedCallbackInternalImplementation
	{
		private static OnLobbyInviteAcceptedCallbackInternal s_Delegate;

		public static OnLobbyInviteAcceptedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyInviteAcceptedCallbackInternal))]
		public static void EntryPoint(ref LobbyInviteAcceptedCallbackInfoInternal data)
		{
		}
	}
}
