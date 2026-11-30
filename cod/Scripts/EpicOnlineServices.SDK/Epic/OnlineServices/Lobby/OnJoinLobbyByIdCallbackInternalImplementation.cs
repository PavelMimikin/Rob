namespace Epic.OnlineServices.Lobby
{
	internal static class OnJoinLobbyByIdCallbackInternalImplementation
	{
		private static OnJoinLobbyByIdCallbackInternal s_Delegate;

		public static OnJoinLobbyByIdCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinLobbyByIdCallbackInternal))]
		public static void EntryPoint(ref JoinLobbyByIdCallbackInfoInternal data)
		{
		}
	}
}
