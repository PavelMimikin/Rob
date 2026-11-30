namespace Epic.OnlineServices.UserInfo
{
	internal static class OnQueryUserInfoByDisplayNameCallbackInternalImplementation
	{
		private static OnQueryUserInfoByDisplayNameCallbackInternal s_Delegate;

		public static OnQueryUserInfoByDisplayNameCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryUserInfoByDisplayNameCallbackInternal))]
		public static void EntryPoint(ref QueryUserInfoByDisplayNameCallbackInfoInternal data)
		{
		}
	}
}
