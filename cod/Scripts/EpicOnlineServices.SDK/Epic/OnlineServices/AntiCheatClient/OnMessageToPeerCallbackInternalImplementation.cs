using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	internal static class OnMessageToPeerCallbackInternalImplementation
	{
		private static OnMessageToPeerCallbackInternal s_Delegate;

		public static OnMessageToPeerCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnMessageToPeerCallbackInternal))]
		public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data)
		{
		}
	}
}
