namespace Epic.OnlineServices.Lobby
{
	internal static class LobbySearchOnFindCallbackInternalImplementation
	{
		private static LobbySearchOnFindCallbackInternal s_Delegate;

		public static LobbySearchOnFindCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(LobbySearchOnFindCallbackInternal))]
		public static void EntryPoint(ref LobbySearchFindCallbackInfoInternal data)
		{
		}
	}
}
