namespace Epic.OnlineServices.RTC;

internal static class OnBlockParticipantCallbackInternalImplementation
{
	private static OnBlockParticipantCallbackInternal s_Delegate;

	public static OnBlockParticipantCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnBlockParticipantCallbackInternal))]
	public static void EntryPoint(ref BlockParticipantCallbackInfoInternal data)
	{
	}
}
