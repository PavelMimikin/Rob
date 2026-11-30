using System.Runtime.InteropServices;
using DevToDev.Core.External.Dependencies.Providers;
using DevToDev.Core.Internal.Domain.Entries.Analytics;
using DevToDev.Core.Internal.Managers;

namespace DevToDev.Analytics.UnityWrapper.Windows.Dependencies.Providers
{
	internal class DeviceProvider : IDeviceProvider
	{
		internal struct OSVERSIONINFOEX
		{
			internal int OSVersionInfoSize;

			internal int MajorVersion;

			internal int MinorVersion;

			internal int BuildNumber;

			internal int PlatformId;

			internal string CSDVersion;

			internal ushort ServicePackMajor;

			internal ushort ServicePackMinor;

			internal short SuiteMask;

			internal byte ProductType;

			internal byte Reserved;
		}

		private readonly ICoppaManager coppaManager;

		[PreserveSig]
		internal static extern int RtlGetVersion(ref OSVERSIONINFOEX versionInfo);

		[PreserveSig]
		internal static extern ushort GetUserDefaultUILanguage();

		public DeviceProvider(ICoppaManager coppaManager)
		{
		}

		public void CoppaControlEnable()
		{
		}

		public string GetSystemLanguage()
		{
			return null;
		}

		public string GetOs()
		{
			return null;
		}

		public string GetOsVersion()
		{
			return null;
		}

		public string GetManufacturer()
		{
			return null;
		}

		public string GetModel()
		{
			return null;
		}

		public int GetTimeZoneOffset()
		{
			return 0;
		}

		public bool? GetIsLimitAdTrackingEnabledState()
		{
			return null;
		}

		public string GetUserAgent()
		{
			return null;
		}

		public string GetAdvertisingId()
		{
			return null;
		}

		public string GetSerialId()
		{
			return null;
		}

		public string GetEasClientDeviceInformationId()
		{
			return null;
		}

		public string GetEngine()
		{
			return null;
		}

		public DeviceType GetDeviceType()
		{
			return DeviceType.Unknown;
		}
	}
}
