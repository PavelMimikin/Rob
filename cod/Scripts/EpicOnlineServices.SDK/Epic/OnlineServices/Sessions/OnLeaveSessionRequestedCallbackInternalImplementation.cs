namespace Epic.OnlineServices.Sessions
{
	internal static class OnLeaveSessionRequestedCallbackInternalImplementation
	{
		private static OnLeaveSessionRequestedCallbackInternal s_Delegate;

		public static OnLeaveSessionRequestedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveSessionRequestedCallbackInternal))]
		public static void EntryPoint(ref LeaveSessionRequestedCallbackInfoInternal data)
		{
		}
	}
}
