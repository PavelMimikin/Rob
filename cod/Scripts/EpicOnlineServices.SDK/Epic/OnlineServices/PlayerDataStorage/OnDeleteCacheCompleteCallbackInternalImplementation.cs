namespace Epic.OnlineServices.PlayerDataStorage
{
	internal static class OnDeleteCacheCompleteCallbackInternalImplementation
	{
		private static OnDeleteCacheCompleteCallbackInternal s_Delegate;

		public static OnDeleteCacheCompleteCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnDeleteCacheCompleteCallbackInternal))]
		public static void EntryPoint(ref DeleteCacheCallbackInfoInternal data)
		{
		}
	}
}
