namespace Epic.OnlineServices.Sessions
{
	internal static class OnStartSessionCallbackInternalImplementation
	{
		private static OnStartSessionCallbackInternal s_Delegate;

		public static OnStartSessionCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnStartSessionCallbackInternal))]
		public static void EntryPoint(ref StartSessionCallbackInfoInternal data)
		{
		}
	}
}
