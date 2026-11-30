namespace Epic.OnlineServices.P2P
{
	internal static class OnRemoteConnectionClosedCallbackInternalImplementation
	{
		private static OnRemoteConnectionClosedCallbackInternal s_Delegate;

		public static OnRemoteConnectionClosedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRemoteConnectionClosedCallbackInternal))]
		public static void EntryPoint(ref OnRemoteConnectionClosedInfoInternal data)
		{
		}
	}
}
