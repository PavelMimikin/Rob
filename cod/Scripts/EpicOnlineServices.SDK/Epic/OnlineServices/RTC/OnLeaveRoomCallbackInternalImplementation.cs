namespace Epic.OnlineServices.RTC
{
	internal static class OnLeaveRoomCallbackInternalImplementation
	{
		private static OnLeaveRoomCallbackInternal s_Delegate;

		public static OnLeaveRoomCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnLeaveRoomCallbackInternal))]
		public static void EntryPoint(ref LeaveRoomCallbackInfoInternal data)
		{
		}
	}
}
