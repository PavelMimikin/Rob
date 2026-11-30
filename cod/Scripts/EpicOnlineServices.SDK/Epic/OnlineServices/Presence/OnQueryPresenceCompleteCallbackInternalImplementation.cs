namespace Epic.OnlineServices.Presence
{
	internal static class OnQueryPresenceCompleteCallbackInternalImplementation
	{
		private static OnQueryPresenceCompleteCallbackInternal s_Delegate;

		public static OnQueryPresenceCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryPresenceCompleteCallbackInternal))]
		public static void EntryPoint(ref QueryPresenceCallbackInfoInternal data)
		{
		}
	}
}
