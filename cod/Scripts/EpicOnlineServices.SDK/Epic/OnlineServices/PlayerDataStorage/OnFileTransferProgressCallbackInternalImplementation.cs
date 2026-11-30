namespace Epic.OnlineServices.PlayerDataStorage
{
	internal static class OnFileTransferProgressCallbackInternalImplementation
	{
		private static OnFileTransferProgressCallbackInternal s_Delegate;

		public static OnFileTransferProgressCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnFileTransferProgressCallbackInternal))]
		public static void EntryPoint(ref FileTransferProgressCallbackInfoInternal data)
		{
		}
	}
}
