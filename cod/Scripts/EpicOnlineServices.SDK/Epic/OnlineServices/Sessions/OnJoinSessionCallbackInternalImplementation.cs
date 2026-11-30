namespace Epic.OnlineServices.Sessions
{
	internal static class OnJoinSessionCallbackInternalImplementation
	{
		private static OnJoinSessionCallbackInternal s_Delegate;

		public static OnJoinSessionCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinSessionCallbackInternal))]
		public static void EntryPoint(ref JoinSessionCallbackInfoInternal data)
		{
		}
	}
}
