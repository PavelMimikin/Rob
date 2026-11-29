namespace Epic.OnlineServices.Stats;

internal static class OnQueryStatsCompleteCallbackInternalImplementation
{
	private static OnQueryStatsCompleteCallbackInternal s_Delegate;

	public static OnQueryStatsCompleteCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnQueryStatsCompleteCallbackInternal))]
	public static void EntryPoint(ref OnQueryStatsCompleteCallbackInfoInternal data)
	{
	}
}
