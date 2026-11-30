namespace Epic.OnlineServices.Mods
{
	internal static class OnUninstallModCallbackInternalImplementation
	{
		private static OnUninstallModCallbackInternal s_Delegate;

		public static OnUninstallModCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnUninstallModCallbackInternal))]
		public static void EntryPoint(ref UninstallModCallbackInfoInternal data)
		{
		}
	}
}
