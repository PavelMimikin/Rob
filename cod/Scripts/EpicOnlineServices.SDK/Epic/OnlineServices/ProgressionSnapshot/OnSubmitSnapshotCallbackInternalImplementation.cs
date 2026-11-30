namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal static class OnSubmitSnapshotCallbackInternalImplementation
	{
		private static OnSubmitSnapshotCallbackInternal s_Delegate;

		public static OnSubmitSnapshotCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnSubmitSnapshotCallbackInternal))]
		public static void EntryPoint(ref SubmitSnapshotCallbackInfoInternal data)
		{
		}
	}
}
