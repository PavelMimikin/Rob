namespace Epic.OnlineServices.RTC;

internal static class OnRoomBeforeJoinCallbackInternalImplementation
{
	private static OnRoomBeforeJoinCallbackInternal s_Delegate;

	public static OnRoomBeforeJoinCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnRoomBeforeJoinCallbackInternal))]
	public static void EntryPoint(ref RoomBeforeJoinCallbackInfoInternal data)
	{
	}
}
