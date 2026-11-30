namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnUpdateParticipantVolumeCallbackInternalImplementation
	{
		private static OnUpdateParticipantVolumeCallbackInternal s_Delegate;

		public static OnUpdateParticipantVolumeCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateParticipantVolumeCallbackInternal))]
		public static void EntryPoint(ref UpdateParticipantVolumeCallbackInfoInternal data)
		{
		}
	}
}
