namespace Epic.OnlineServices.PlayerDataStorage
{
	internal static class OnReadFileDataCallbackInternalImplementation
	{
		private static OnReadFileDataCallbackInternal s_Delegate;

		public static OnReadFileDataCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnReadFileDataCallbackInternal))]
		public static ReadResult EntryPoint(ref ReadFileDataCallbackInfoInternal data)
		{
			return (ReadResult)0;
		}
	}
}
