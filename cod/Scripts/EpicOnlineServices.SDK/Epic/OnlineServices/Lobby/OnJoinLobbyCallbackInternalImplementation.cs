namespace Epic.OnlineServices.Lobby
{
	internal static class OnJoinLobbyCallbackInternalImplementation
	{
		private static OnJoinLobbyCallbackInternal s_Delegate;

		public static OnJoinLobbyCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinLobbyCallbackInternal))]
		public static void EntryPoint(ref JoinLobbyCallbackInfoInternal data)
		{
		}
	}
}
