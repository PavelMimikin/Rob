namespace Epic.OnlineServices.CustomInvites
{
	internal static class OnRejectRequestToJoinCallbackInternalImplementation
	{
		private static OnRejectRequestToJoinCallbackInternal s_Delegate;

		public static OnRejectRequestToJoinCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRejectRequestToJoinCallbackInternal))]
		public static void EntryPoint(ref RejectRequestToJoinCallbackInfoInternal data)
		{
		}
	}
}
