namespace Epic.OnlineServices.Lobby
{
	internal static class OnUpdateLobbyCallbackInternalImplementation
	{
		private static OnUpdateLobbyCallbackInternal s_Delegate;

		public static OnUpdateLobbyCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateLobbyCallbackInternal))]
		public static void EntryPoint(ref UpdateLobbyCallbackInfoInternal data)
		{
		}
	}
}
