using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal static class OnMessageToClientCallbackInternalImplementation
	{
		private static OnMessageToClientCallbackInternal s_Delegate;

		public static OnMessageToClientCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnMessageToClientCallbackInternal))]
		public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data)
		{
		}
	}
}
