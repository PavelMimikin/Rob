namespace Epic.OnlineServices.Presence
{
	internal static class OnPresenceChangedCallbackInternalImplementation
	{
		private static OnPresenceChangedCallbackInternal s_Delegate;

		public static OnPresenceChangedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnPresenceChangedCallbackInternal))]
		public static void EntryPoint(ref PresenceChangedCallbackInfoInternal data)
		{
		}
	}
}
