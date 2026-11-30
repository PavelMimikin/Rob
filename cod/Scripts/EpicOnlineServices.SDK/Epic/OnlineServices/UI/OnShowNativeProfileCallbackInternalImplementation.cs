namespace Epic.OnlineServices.UI
{
	internal static class OnShowNativeProfileCallbackInternalImplementation
	{
		private static OnShowNativeProfileCallbackInternal s_Delegate;

		public static OnShowNativeProfileCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnShowNativeProfileCallbackInternal))]
		public static void EntryPoint(ref ShowNativeProfileCallbackInfoInternal data)
		{
		}
	}
}
