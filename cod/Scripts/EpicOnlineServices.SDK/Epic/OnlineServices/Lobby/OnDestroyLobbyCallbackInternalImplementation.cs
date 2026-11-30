namespace Epic.OnlineServices.Lobby
{
	internal static class OnDestroyLobbyCallbackInternalImplementation
	{
		private static OnDestroyLobbyCallbackInternal s_Delegate;

		public static OnDestroyLobbyCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDestroyLobbyCallbackInternal))]
		public static void EntryPoint(ref DestroyLobbyCallbackInfoInternal data)
		{
		}
	}
}
