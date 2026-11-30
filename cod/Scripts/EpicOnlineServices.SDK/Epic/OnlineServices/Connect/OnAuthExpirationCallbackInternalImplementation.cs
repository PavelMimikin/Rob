namespace Epic.OnlineServices.Connect
{
	internal static class OnAuthExpirationCallbackInternalImplementation
	{
		private static OnAuthExpirationCallbackInternal s_Delegate;

		public static OnAuthExpirationCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnAuthExpirationCallbackInternal))]
		public static void EntryPoint(ref AuthExpirationCallbackInfoInternal data)
		{
		}
	}
}
