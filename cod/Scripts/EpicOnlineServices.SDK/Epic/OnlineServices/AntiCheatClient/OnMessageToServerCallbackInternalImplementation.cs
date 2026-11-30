namespace Epic.OnlineServices.AntiCheatClient
{
	internal static class OnMessageToServerCallbackInternalImplementation
	{
		private static OnMessageToServerCallbackInternal s_Delegate;

		public static OnMessageToServerCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnMessageToServerCallbackInternal))]
		public static void EntryPoint(ref OnMessageToServerCallbackInfoInternal data)
		{
		}
	}
}
