namespace Epic.OnlineServices.UserInfo
{
	internal static class OnQueryUserInfoByExternalAccountCallbackInternalImplementation
	{
		private static OnQueryUserInfoByExternalAccountCallbackInternal s_Delegate;

		public static OnQueryUserInfoByExternalAccountCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryUserInfoByExternalAccountCallbackInternal))]
		public static void EntryPoint(ref QueryUserInfoByExternalAccountCallbackInfoInternal data)
		{
		}
	}
}
