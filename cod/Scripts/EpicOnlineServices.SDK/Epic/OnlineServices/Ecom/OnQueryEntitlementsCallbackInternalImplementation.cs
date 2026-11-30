namespace Epic.OnlineServices.Ecom
{
	internal static class OnQueryEntitlementsCallbackInternalImplementation
	{
		private static OnQueryEntitlementsCallbackInternal s_Delegate;

		public static OnQueryEntitlementsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryEntitlementsCallbackInternal))]
		public static void EntryPoint(ref QueryEntitlementsCallbackInfoInternal data)
		{
		}
	}
}
