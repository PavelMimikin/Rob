namespace Epic.OnlineServices.Lobby
{
	internal static class OnLeaveLobbyCallbackInternalImplementation
	{
		private static OnLeaveLobbyCallbackInternal s_Delegate;

		public static OnLeaveLobbyCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveLobbyCallbackInternal))]
		public static void EntryPoint(ref LeaveLobbyCallbackInfoInternal data)
		{
		}
	}
}
