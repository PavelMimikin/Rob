namespace Epic.OnlineServices.AntiCheatClient
{
	internal static class OnClientIntegrityViolatedCallbackInternalImplementation
	{
		private static OnClientIntegrityViolatedCallbackInternal s_Delegate;

		public static OnClientIntegrityViolatedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnClientIntegrityViolatedCallbackInternal))]
		public static void EntryPoint(ref OnClientIntegrityViolatedCallbackInfoInternal data)
		{
		}
	}
}
