namespace Epic.OnlineServices.RTC
{
	internal static class OnDisconnectedCallbackInternalImplementation
	{
		private static OnDisconnectedCallbackInternal s_Delegate;

		public static OnDisconnectedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDisconnectedCallbackInternal))]
		public static void EntryPoint(ref DisconnectedCallbackInfoInternal data)
		{
		}
	}
}
