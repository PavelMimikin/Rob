namespace Epic.OnlineServices.P2P
{
	internal static class OnIncomingPacketQueueFullCallbackInternalImplementation
	{
		private static OnIncomingPacketQueueFullCallbackInternal s_Delegate;

		public static OnIncomingPacketQueueFullCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnIncomingPacketQueueFullCallbackInternal))]
		public static void EntryPoint(ref OnIncomingPacketQueueFullInfoInternal data)
		{
		}
	}
}
