namespace Epic.OnlineServices.Lobby
{
	internal static class OnLobbyInviteReceivedCallbackInternalImplementation
	{
		private static OnLobbyInviteReceivedCallbackInternal s_Delegate;

		public static OnLobbyInviteReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyInviteReceivedCallbackInternal))]
		public static void EntryPoint(ref LobbyInviteReceivedCallbackInfoInternal data)
		{
		}
	}
}
