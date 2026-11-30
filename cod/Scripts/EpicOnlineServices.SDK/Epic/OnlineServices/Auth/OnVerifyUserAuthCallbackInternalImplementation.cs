namespace Epic.OnlineServices.Auth
{
	internal static class OnVerifyUserAuthCallbackInternalImplementation
	{
		private static OnVerifyUserAuthCallbackInternal s_Delegate;

		public static OnVerifyUserAuthCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnVerifyUserAuthCallbackInternal))]
		public static void EntryPoint(ref VerifyUserAuthCallbackInfoInternal data)
		{
		}
	}
}
