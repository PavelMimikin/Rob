namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnAcceptRequestToJoinCallbackInternalImplementation
	{
		private static OnAcceptRequestToJoinCallbackInternal s_Delegate;

		public static OnAcceptRequestToJoinCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnAcceptRequestToJoinCallbackInternal))]
		public static void EntryPoint(ref AcceptRequestToJoinCallbackInfoInternal data)
		{
		}
	}
}
