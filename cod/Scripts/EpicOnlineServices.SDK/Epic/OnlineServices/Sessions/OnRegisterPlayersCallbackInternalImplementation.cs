namespace Epic.OnlineServices.Sessions
{
	internal static class OnRegisterPlayersCallbackInternalImplementation
	{
		private static OnRegisterPlayersCallbackInternal s_Delegate;

		public static OnRegisterPlayersCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRegisterPlayersCallbackInternal))]
		public static void EntryPoint(ref RegisterPlayersCallbackInfoInternal data)
		{
		}
	}
}
