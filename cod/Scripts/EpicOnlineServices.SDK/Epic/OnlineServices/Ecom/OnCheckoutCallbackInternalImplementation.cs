namespace Epic.OnlineServices.Ecom
{
	internal static class OnCheckoutCallbackInternalImplementation
	{
		private static OnCheckoutCallbackInternal s_Delegate;

		public static OnCheckoutCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnCheckoutCallbackInternal))]
		public static void EntryPoint(ref CheckoutCallbackInfoInternal data)
		{
		}
	}
}
