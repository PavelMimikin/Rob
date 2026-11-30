namespace Epic.OnlineServices.Mods
{
	internal static class OnInstallModCallbackInternalImplementation
	{
		private static OnInstallModCallbackInternal s_Delegate;

		public static OnInstallModCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnInstallModCallbackInternal))]
		public static void EntryPoint(ref InstallModCallbackInfoInternal data)
		{
		}
	}
}
