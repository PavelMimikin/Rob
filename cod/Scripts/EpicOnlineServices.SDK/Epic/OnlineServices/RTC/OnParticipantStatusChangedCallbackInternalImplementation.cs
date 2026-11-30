namespace Epic.OnlineServices.RTC
{
	internal static class OnParticipantStatusChangedCallbackInternalImplementation
	{
		private static OnParticipantStatusChangedCallbackInternal s_Delegate;

		public static OnParticipantStatusChangedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnParticipantStatusChangedCallbackInternal))]
		public static void EntryPoint(ref ParticipantStatusChangedCallbackInfoInternal data)
		{
		}
	}
}
