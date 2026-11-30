namespace Epic.OnlineServices.Ecom
{
	internal static class OnRedeemEntitlementsCallbackInternalImplementation
	{
		private static OnRedeemEntitlementsCallbackInternal s_Delegate;

		public static OnRedeemEntitlementsCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnRedeemEntitlementsCallbackInternal))]
		public static void EntryPoint(ref RedeemEntitlementsCallbackInfoInternal data)
		{
		}
	}
}
