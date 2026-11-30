namespace Epic.OnlineServices.RTCData
{
	internal static class OnDataReceivedCallbackInternalImplementation
	{
		private static OnDataReceivedCallbackInternal s_Delegate;

		public static OnDataReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDataReceivedCallbackInternal))]
		public static void EntryPoint(ref DataReceivedCallbackInfoInternal data)
		{
		}
	}
}
