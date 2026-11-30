namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnRequestToJoinReceivedCallbackInternalImplementation
	{
		private static OnRequestToJoinReceivedCallbackInternal s_Delegate;

		public static OnRequestToJoinReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinReceivedCallbackInternal))]
		public static void EntryPoint(ref RequestToJoinReceivedCallbackInfoInternal data)
		{
		}
	}
}
