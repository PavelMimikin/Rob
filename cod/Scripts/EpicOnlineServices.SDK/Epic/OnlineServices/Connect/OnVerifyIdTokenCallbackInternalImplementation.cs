namespace Epic.OnlineServices.Connect
{
	internal static class OnVerifyIdTokenCallbackInternalImplementation
	{
		private static OnVerifyIdTokenCallbackInternal s_Delegate;

		public static OnVerifyIdTokenCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnVerifyIdTokenCallbackInternal))]
		public static void EntryPoint(ref VerifyIdTokenCallbackInfoInternal data)
		{
		}
	}
}
