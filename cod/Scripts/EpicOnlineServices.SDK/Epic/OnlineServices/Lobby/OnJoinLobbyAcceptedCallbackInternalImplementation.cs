namespace Epic.OnlineServices.Lobby
{
	internal static class OnJoinLobbyAcceptedCallbackInternalImplementation
	{
		private static OnJoinLobbyAcceptedCallbackInternal s_Delegate;

		public static OnJoinLobbyAcceptedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinLobbyAcceptedCallbackInternal))]
		public static void EntryPoint(ref JoinLobbyAcceptedCallbackInfoInternal data)
		{
		}
	}
}
