namespace Epic.OnlineServices.Mods
{
	internal static class OnUpdateModCallbackInternalImplementation
	{
		private static OnUpdateModCallbackInternal s_Delegate;

		public static OnUpdateModCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateModCallbackInternal))]
		public static void EntryPoint(ref UpdateModCallbackInfoInternal data)
		{
		}
	}
}
