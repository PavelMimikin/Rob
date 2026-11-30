namespace Epic.OnlineServices.P2P
{
	internal static class OnIncomingConnectionRequestCallbackInternalImplementation
	{
		private static OnIncomingConnectionRequestCallbackInternal s_Delegate;

		public static OnIncomingConnectionRequestCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnIncomingConnectionRequestCallbackInternal))]
		public static void EntryPoint(ref OnIncomingConnectionRequestInfoInternal data)
		{
		}
	}
}
