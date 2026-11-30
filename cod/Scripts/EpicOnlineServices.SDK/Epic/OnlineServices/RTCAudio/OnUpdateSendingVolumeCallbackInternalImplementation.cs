namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnUpdateSendingVolumeCallbackInternalImplementation
	{
		private static OnUpdateSendingVolumeCallbackInternal s_Delegate;

		public static OnUpdateSendingVolumeCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateSendingVolumeCallbackInternal))]
		public static void EntryPoint(ref UpdateSendingVolumeCallbackInfoInternal data)
		{
		}
	}
}
