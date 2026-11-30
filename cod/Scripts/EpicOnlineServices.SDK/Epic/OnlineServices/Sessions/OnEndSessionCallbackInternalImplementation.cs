namespace Epic.OnlineServices.Sessions
{
	internal static class OnEndSessionCallbackInternalImplementation
	{
		private static OnEndSessionCallbackInternal s_Delegate;

		public static OnEndSessionCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnEndSessionCallbackInternal))]
		public static void EntryPoint(ref EndSessionCallbackInfoInternal data)
		{
		}
	}
}
