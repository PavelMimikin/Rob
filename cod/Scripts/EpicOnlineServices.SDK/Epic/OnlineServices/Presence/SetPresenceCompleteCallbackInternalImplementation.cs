namespace Epic.OnlineServices.Presence
{
	internal static class SetPresenceCompleteCallbackInternalImplementation
	{
		private static SetPresenceCompleteCallbackInternal s_Delegate;

		public static SetPresenceCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(SetPresenceCompleteCallbackInternal))]
		public static void EntryPoint(ref SetPresenceCallbackInfoInternal data)
		{
		}
	}
}
