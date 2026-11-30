namespace Epic.OnlineServices.P2P
{
	internal static class OnPeerConnectionInterruptedCallbackInternalImplementation
	{
		private static OnPeerConnectionInterruptedCallbackInternal s_Delegate;

		public static OnPeerConnectionInterruptedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnPeerConnectionInterruptedCallbackInternal))]
		public static void EntryPoint(ref OnPeerConnectionInterruptedInfoInternal data)
		{
		}
	}
}
