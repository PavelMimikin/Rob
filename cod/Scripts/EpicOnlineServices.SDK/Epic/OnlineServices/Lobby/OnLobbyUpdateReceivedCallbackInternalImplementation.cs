namespace Epic.OnlineServices.Lobby
{
	internal static class OnLobbyUpdateReceivedCallbackInternalImplementation
	{
		private static OnLobbyUpdateReceivedCallbackInternal s_Delegate;

		public static OnLobbyUpdateReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLobbyUpdateReceivedCallbackInternal))]
		public static void EntryPoint(ref LobbyUpdateReceivedCallbackInfoInternal data)
		{
		}
	}
}
