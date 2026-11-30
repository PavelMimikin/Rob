namespace Epic.OnlineServices.PlayerDataStorage
{
	internal static class OnDuplicateFileCompleteCallbackInternalImplementation
	{
		private static OnDuplicateFileCompleteCallbackInternal s_Delegate;

		public static OnDuplicateFileCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDuplicateFileCompleteCallbackInternal))]
		public static void EntryPoint(ref DuplicateFileCallbackInfoInternal data)
		{
		}
	}
}
