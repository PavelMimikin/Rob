namespace Epic.OnlineServices.Connect
{
	internal static class OnLoginStatusChangedCallbackInternalImplementation
	{
		private static OnLoginStatusChangedCallbackInternal s_Delegate;

		public static OnLoginStatusChangedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLoginStatusChangedCallbackInternal))]
		public static void EntryPoint(ref LoginStatusChangedCallbackInfoInternal data)
		{
		}
	}
}
