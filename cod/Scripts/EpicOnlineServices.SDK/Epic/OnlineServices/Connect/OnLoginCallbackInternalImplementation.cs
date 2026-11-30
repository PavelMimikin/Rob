namespace Epic.OnlineServices.Connect
{
	internal static class OnLoginCallbackInternalImplementation
	{
		private static OnLoginCallbackInternal s_Delegate;

		public static OnLoginCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLoginCallbackInternal))]
		public static void EntryPoint(ref LoginCallbackInfoInternal data)
		{
		}
	}
}
