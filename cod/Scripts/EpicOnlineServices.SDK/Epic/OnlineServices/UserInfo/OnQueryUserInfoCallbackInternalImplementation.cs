namespace Epic.OnlineServices.UserInfo
{
	internal static class OnQueryUserInfoCallbackInternalImplementation
	{
		private static OnQueryUserInfoCallbackInternal s_Delegate;

		public static OnQueryUserInfoCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryUserInfoCallbackInternal))]
		public static void EntryPoint(ref QueryUserInfoCallbackInfoInternal data)
		{
		}
	}
}
