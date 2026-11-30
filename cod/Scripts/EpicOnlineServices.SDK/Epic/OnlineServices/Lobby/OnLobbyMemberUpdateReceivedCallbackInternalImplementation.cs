namespace Epic.OnlineServices.Lobby
{
	internal static class OnLobbyMemberUpdateReceivedCallbackInternalImplementation
	{
		private static OnLobbyMemberUpdateReceivedCallbackInternal s_Delegate;

		public static OnLobbyMemberUpdateReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyMemberUpdateReceivedCallbackInternal))]
		public static void EntryPoint(ref LobbyMemberUpdateReceivedCallbackInfoInternal data)
		{
		}
	}
}
