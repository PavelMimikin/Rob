namespace Epic.OnlineServices.UI
{
	internal static class OnScreenKeyboardRequestedCallbackInternalImplementation
	{
		private static OnScreenKeyboardRequestedCallbackInternal s_Delegate;

		public static OnScreenKeyboardRequestedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnScreenKeyboardRequestedCallbackInternal))]
		public static void EntryPoint(ref OnScreenKeyboardRequestedCallbackInfoInternal data)
		{
		}
	}
}
