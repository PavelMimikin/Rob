namespace Epic.OnlineServices.Lobby
{
	internal static class OnJoinRTCRoomCallbackInternalImplementation
	{
		private static OnJoinRTCRoomCallbackInternal s_Delegate;

		public static OnJoinRTCRoomCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnJoinRTCRoomCallbackInternal))]
		public static void EntryPoint(ref JoinRTCRoomCallbackInfoInternal data)
		{
		}
	}
}
