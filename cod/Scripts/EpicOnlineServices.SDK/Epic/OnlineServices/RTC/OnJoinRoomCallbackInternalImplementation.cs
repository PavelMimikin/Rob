namespace Epic.OnlineServices.RTC
{
	internal static class OnJoinRoomCallbackInternalImplementation
	{
		private static OnJoinRoomCallbackInternal s_Delegate;

		public static OnJoinRoomCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinRoomCallbackInternal))]
		public static void EntryPoint(ref JoinRoomCallbackInfoInternal data)
		{
		}
	}
}
