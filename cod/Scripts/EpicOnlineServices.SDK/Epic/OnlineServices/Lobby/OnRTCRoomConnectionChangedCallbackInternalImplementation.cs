namespace Epic.OnlineServices.Lobby
{
	internal static class OnRTCRoomConnectionChangedCallbackInternalImplementation
	{
		private static OnRTCRoomConnectionChangedCallbackInternal s_Delegate;

		public static OnRTCRoomConnectionChangedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRTCRoomConnectionChangedCallbackInternal))]
		public static void EntryPoint(ref RTCRoomConnectionChangedCallbackInfoInternal data)
		{
		}
	}
}
