namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnParticipantUpdatedCallbackInternalImplementation
	{
		private static OnParticipantUpdatedCallbackInternal s_Delegate;

		public static OnParticipantUpdatedCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnParticipantUpdatedCallbackInternal))]
		public static void EntryPoint(ref ParticipantUpdatedCallbackInfoInternal data)
		{
		}
	}
}
