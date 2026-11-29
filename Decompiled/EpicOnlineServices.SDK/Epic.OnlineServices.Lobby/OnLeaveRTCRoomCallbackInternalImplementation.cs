namespace Epic.OnlineServices.Lobby;

internal static class OnLeaveRTCRoomCallbackInternalImplementation
{
	private static OnLeaveRTCRoomCallbackInternal s_Delegate;

	public static OnLeaveRTCRoomCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnLeaveRTCRoomCallbackInternal))]
	public static void EntryPoint(ref LeaveRTCRoomCallbackInfoInternal data)
	{
	}
}
