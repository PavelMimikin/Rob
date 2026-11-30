namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnRequestToJoinAcceptedCallbackInternalImplementation
	{
		private static OnRequestToJoinAcceptedCallbackInternal s_Delegate;

		public static OnRequestToJoinAcceptedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRequestToJoinAcceptedCallbackInternal))]
		public static void EntryPoint(ref OnRequestToJoinAcceptedCallbackInfoInternal data)
		{
		}
	}
}
