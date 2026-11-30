namespace Epic.OnlineServices.P2P
{
	internal static class OnQueryNATTypeCompleteCallbackInternalImplementation
	{
		private static OnQueryNATTypeCompleteCallbackInternal s_Delegate;

		public static OnQueryNATTypeCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryNATTypeCompleteCallbackInternal))]
		public static void EntryPoint(ref OnQueryNATTypeCompleteInfoInternal data)
		{
		}
	}
}
