namespace Epic.OnlineServices.KWS
{
	internal static class OnUpdateParentEmailCallbackInternalImplementation
	{
		private static OnUpdateParentEmailCallbackInternal s_Delegate;

		public static OnUpdateParentEmailCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateParentEmailCallbackInternal))]
		public static void EntryPoint(ref UpdateParentEmailCallbackInfoInternal data)
		{
		}
	}
}
