namespace Epic.OnlineServices.RTCAudio
{
	internal static class OnQueryOutputDevicesInformationCallbackInternalImplementation
	{
		private static OnQueryOutputDevicesInformationCallbackInternal s_Delegate;

		public static OnQueryOutputDevicesInformationCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOutputDevicesInformationCallbackInternal))]
		public static void EntryPoint(ref OnQueryOutputDevicesInformationCallbackInfoInternal data)
		{
		}
	}
}
