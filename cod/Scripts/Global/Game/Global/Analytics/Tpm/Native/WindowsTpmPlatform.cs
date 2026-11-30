using System;

namespace Game.Global.Analytics.Tpm.Native
{
	public sealed class WindowsTpmPlatform : ITpmPlatform
	{
		private const int OsVersionMajorOffset = 4;

		private const int OsVersionMinorOffset = 8;

		private const int OsVersionBuildOffset = 12;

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

		private static void ClearBuffer(IntPtr buffer, int size)
		{
		}
	}
}
