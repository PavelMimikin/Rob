namespace Epic.OnlineServices.Logging;

internal static class LogMessageFuncInternalImplementation
{
	private static LogMessageFuncInternal s_Delegate;

	public static LogMessageFuncInternal Delegate => null;

	[MonoPInvokeCallback(typeof(LogMessageFuncInternal))]
	public static void EntryPoint(ref LogMessageInternal message)
	{
	}
}
