namespace Epic.OnlineServices.Lobby
{
	internal static class OnCreateLobbyCallbackInternalImplementation
	{
		private static OnCreateLobbyCallbackInternal s_Delegate;

		public static OnCreateLobbyCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnCreateLobbyCallbackInternal))]
		public static void EntryPoint(ref CreateLobbyCallbackInfoInternal data)
		{
		}
	}
}
