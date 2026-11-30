using DevToDev.Core.Internal.Domain.Entries.Analytics;

namespace DevToDev.Core.External.Dependencies.Providers
{
	internal interface IDeviceProvider
	{
		void CoppaControlEnable();

		string GetSystemLanguage();

		string GetOs();

		string GetOsVersion();

		string GetManufacturer();

		string GetModel();

		int GetTimeZoneOffset();

		bool? GetIsLimitAdTrackingEnabledState();

		string GetUserAgent();

		string GetAdvertisingId();

		string GetSerialId();

		string GetEasClientDeviceInformationId();

		string GetEngine();

		DeviceType GetDeviceType();
	}
}
