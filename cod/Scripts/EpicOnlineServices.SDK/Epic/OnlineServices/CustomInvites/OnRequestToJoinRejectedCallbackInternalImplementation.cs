namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnRequestToJoinRejectedCallbackInternalImplementation
	{
		private static OnRequestToJoinRejectedCallbackInternal s_Delegate;

		public static OnRequestToJoinRejectedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinRejectedCallbackInternal))]
		public static void EntryPoint(ref OnRequestToJoinRejectedCallbackInfoInternal data)
		{
		}
	}
}
