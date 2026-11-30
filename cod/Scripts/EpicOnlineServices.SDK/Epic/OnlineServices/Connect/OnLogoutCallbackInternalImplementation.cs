namespace Epic.OnlineServices.Connect
{
	internal static class OnLogoutCallbackInternalImplementation
	{
		private static OnLogoutCallbackInternal s_Delegate;

		public static OnLogoutCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLogoutCallbackInternal))]
		public static void EntryPoint(ref LogoutCallbackInfoInternal data)
		{
		}
	}
}
