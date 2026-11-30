namespace Game.Global.Analytics.Tpm.Native
{
	public sealed class UnsupportedTpmPlatform : ITpmPlatform
	{
		public bool IsSupported
		{
			get
			{
				return false;
			}
		}

		public string GetWindowsVersion()
		{
			return null;
		}

		public NativeResult<uint> GetTpmVersion()
		{
			return default(NativeResult<uint>);
		}

		public NativeResult<IPcpProvider> OpenPcpProvider()
		{
			return default(NativeResult<IPcpProvider>);
		}

		public NativeResult<ITbsContext> OpenTbsContext()
		{
			return default(NativeResult<ITbsContext>);
		}
	}
}
