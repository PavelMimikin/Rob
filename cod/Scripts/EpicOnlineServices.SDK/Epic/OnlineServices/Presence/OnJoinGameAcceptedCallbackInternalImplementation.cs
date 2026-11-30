namespace Epic.OnlineServices.Presence
{
	internal static class OnJoinGameAcceptedCallbackInternalImplementation
	{
		private static OnJoinGameAcceptedCallbackInternal s_Delegate;

		public static OnJoinGameAcceptedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinGameAcceptedCallbackInternal))]
		public static void EntryPoint(ref JoinGameAcceptedCallbackInfoInternal data)
		{
		}
	}
}
