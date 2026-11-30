using DevToDev.Core.Internal.Backends;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Managers
{
	internal interface IStateManager
	{
		bool AreDeviceIdentifiersActive { get; }

		bool IsProjectActive { get; }

		bool IsUserActive { get; }

		string PlatformKey { get; }

		void SetPlatformKey(string platformKey);

		DeviceIdentifiersEntry GetActiveDeviceIdentifiers();

		void ActivateDeviceIdentifiers(DeviceIdentifiersEntry identifiers);

		ProjectEntry GetActiveProject();

		void ActivateProject(ProjectEntry entry);

		UserEntry GetActiveUser();

		Identifiers GetIdentifiers();

		Versions GetVersion();

		ExcludeEvents GetExclude();

		void ActivateUser(UserEntry userEntry);

		BackendUserCard GetUserCard();

		string GetOsVersion();

		string GetLocale();

		long GetReportMemorySize();

		void ChangeValidStateOfDeviceIdentifiers(bool state);

		void UpdateDeviceIdentifiers(long devtodevId, string crossplatformId, long devtodevIdTimeStamp);
	}
}
