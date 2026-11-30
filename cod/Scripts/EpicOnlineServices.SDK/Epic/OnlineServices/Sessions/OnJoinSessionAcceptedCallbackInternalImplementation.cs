namespace Epic.OnlineServices.Sessions
{
	internal static class OnJoinSessionAcceptedCallbackInternalImplementation
	{
		private static OnJoinSessionAcceptedCallbackInternal s_Delegate;

		public static OnJoinSessionAcceptedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinSessionAcceptedCallbackInternal))]
		public static void EntryPoint(ref JoinSessionAcceptedCallbackInfoInternal data)
		{
		}
	}
}
