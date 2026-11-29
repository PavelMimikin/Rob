namespace Epic.OnlineServices.RTCAdmin;

internal static class OnQueryJoinRoomTokenCompleteCallbackInternalImplementation
{
	private static OnQueryJoinRoomTokenCompleteCallbackInternal s_Delegate;

	public static OnQueryJoinRoomTokenCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryJoinRoomTokenCompleteCallbackInternal))]
	public static void EntryPoint(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data)
	{
	}
}
