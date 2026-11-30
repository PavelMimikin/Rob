namespace Epic.OnlineServices.Lobby
{
	internal static class OnLobbyMemberStatusReceivedCallbackInternalImplementation
	{
		private static OnLobbyMemberStatusReceivedCallbackInternal s_Delegate;

		public static OnLobbyMemberStatusReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyMemberStatusReceivedCallbackInternal))]
		public static void EntryPoint(ref LobbyMemberStatusReceivedCallbackInfoInternal data)
		{
		}
	}
}
