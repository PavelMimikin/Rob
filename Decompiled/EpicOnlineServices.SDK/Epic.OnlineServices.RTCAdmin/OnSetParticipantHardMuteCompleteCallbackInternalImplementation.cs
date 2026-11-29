namespace Epic.OnlineServices.RTCAdmin;

internal static class OnSetParticipantHardMuteCompleteCallbackInternalImplementation
{
	private static OnSetParticipantHardMuteCompleteCallbackInternal s_Delegate;

	public static OnSetParticipantHardMuteCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnSetParticipantHardMuteCompleteCallbackInternal))]
	public static void EntryPoint(ref SetParticipantHardMuteCompleteCallbackInfoInternal data)
	{
	}
}
