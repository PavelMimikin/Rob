namespace Epic.OnlineServices.Sessions
{
	internal static class OnDestroySessionCallbackInternalImplementation
	{
		private static OnDestroySessionCallbackInternal s_Delegate;

		public static OnDestroySessionCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDestroySessionCallbackInternal))]
		public static void EntryPoint(ref DestroySessionCallbackInfoInternal data)
		{
		}
	}
}
