namespace Epic.OnlineServices.UI
{
	internal static class OnShowBlockPlayerCallbackInternalImplementation
	{
		private static OnShowBlockPlayerCallbackInternal s_Delegate;

		public static OnShowBlockPlayerCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnShowBlockPlayerCallbackInternal))]
		public static void EntryPoint(ref OnShowBlockPlayerCallbackInfoInternal data)
		{
		}
	}
}
