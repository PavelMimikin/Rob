namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnRequestToJoinResponseReceivedCallbackInternalImplementation
	{
		private static OnRequestToJoinResponseReceivedCallbackInternal s_Delegate;

		public static OnRequestToJoinResponseReceivedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinResponseReceivedCallbackInternal))]
		public static void EntryPoint(ref RequestToJoinResponseReceivedCallbackInfoInternal data)
		{
		}
	}
}
