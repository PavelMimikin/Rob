namespace Epic.OnlineServices.Lobby
{
	internal static class OnLobbyInviteRejectedCallbackInternalImplementation
	{
		private static OnLobbyInviteRejectedCallbackInternal s_Delegate;

		public static OnLobbyInviteRejectedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyInviteRejectedCallbackInternal))]
		public static void EntryPoint(ref LobbyInviteRejectedCallbackInfoInternal data)
		{
		}
	}
}
