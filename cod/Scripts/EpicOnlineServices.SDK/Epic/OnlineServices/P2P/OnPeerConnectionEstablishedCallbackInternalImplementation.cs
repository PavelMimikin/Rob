namespace Epic.OnlineServices.P2P
{
	internal static class OnPeerConnectionEstablishedCallbackInternalImplementation
	{
		private static OnPeerConnectionEstablishedCallbackInternal s_Delegate;

		public static OnPeerConnectionEstablishedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnPeerConnectionEstablishedCallbackInternal))]
		public static void EntryPoint(ref OnPeerConnectionEstablishedInfoInternal data)
		{
		}
	}
}
