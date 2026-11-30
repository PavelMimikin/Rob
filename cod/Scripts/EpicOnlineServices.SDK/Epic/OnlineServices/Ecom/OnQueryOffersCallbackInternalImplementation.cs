namespace Epic.OnlineServices.Ecom
{
	internal static class OnQueryOffersCallbackInternalImplementation
	{
		private static OnQueryOffersCallbackInternal s_Delegate;

		public static OnQueryOffersCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOffersCallbackInternal))]
		public static void EntryPoint(ref QueryOffersCallbackInfoInternal data)
		{
		}
	}
}
