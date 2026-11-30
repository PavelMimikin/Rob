namespace Epic.OnlineServices.Connect
{
	internal static class OnUnlinkAccountCallbackInternalImplementation
	{
		private static OnUnlinkAccountCallbackInternal s_Delegate;

		public static OnUnlinkAccountCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUnlinkAccountCallbackInternal))]
		public static void EntryPoint(ref UnlinkAccountCallbackInfoInternal data)
		{
		}
	}
}
