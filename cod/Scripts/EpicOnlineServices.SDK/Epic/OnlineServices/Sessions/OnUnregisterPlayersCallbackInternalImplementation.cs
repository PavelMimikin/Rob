namespace Epic.OnlineServices.Sessions
{
	internal static class OnUnregisterPlayersCallbackInternalImplementation
	{
		private static OnUnregisterPlayersCallbackInternal s_Delegate;

		public static OnUnregisterPlayersCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUnregisterPlayersCallbackInternal))]
		public static void EntryPoint(ref UnregisterPlayersCallbackInfoInternal data)
		{
		}
	}
}
