namespace Epic.OnlineServices.PlayerDataStorage
{
	internal static class OnDeleteFileCompleteCallbackInternalImplementation
	{
		private static OnDeleteFileCompleteCallbackInternal s_Delegate;

		public static OnDeleteFileCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDeleteFileCompleteCallbackInternal))]
		public static void EntryPoint(ref DeleteFileCallbackInfoInternal data)
		{
		}
	}
}
