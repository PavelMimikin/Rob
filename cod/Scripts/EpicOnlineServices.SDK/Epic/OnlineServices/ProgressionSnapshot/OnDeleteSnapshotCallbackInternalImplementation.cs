namespace Epic.OnlineServices.ProgressionSnapshot
{
	internal static class OnDeleteSnapshotCallbackInternalImplementation
	{
		private static OnDeleteSnapshotCallbackInternal s_Delegate;

		public static OnDeleteSnapshotCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDeleteSnapshotCallbackInternal))]
		public static void EntryPoint(ref DeleteSnapshotCallbackInfoInternal data)
		{
		}
	}
}
