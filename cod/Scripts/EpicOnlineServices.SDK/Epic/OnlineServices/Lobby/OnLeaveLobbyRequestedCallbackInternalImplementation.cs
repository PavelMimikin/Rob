namespace Epic.OnlineServices.Lobby
{
	internal static class OnLeaveLobbyRequestedCallbackInternalImplementation
	{
		private static OnLeaveLobbyRequestedCallbackInternal s_Delegate;

		public static OnLeaveLobbyRequestedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveLobbyRequestedCallbackInternal))]
		public static void EntryPoint(ref LeaveLobbyRequestedCallbackInfoInternal data)
		{
		}
	}
}
