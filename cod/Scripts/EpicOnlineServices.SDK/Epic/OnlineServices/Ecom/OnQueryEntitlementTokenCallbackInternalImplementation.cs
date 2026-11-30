namespace Epic.OnlineServices.Ecom
{
	internal static class OnQueryEntitlementTokenCallbackInternalImplementation
	{
		private static OnQueryEntitlementTokenCallbackInternal s_Delegate;

		public static OnQueryEntitlementTokenCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryEntitlementTokenCallbackInternal))]
		public static void EntryPoint(ref QueryEntitlementTokenCallbackInfoInternal data)
		{
		}
	}
}
