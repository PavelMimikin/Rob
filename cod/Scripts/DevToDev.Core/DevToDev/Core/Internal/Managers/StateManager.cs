using DevToDev.Core.External.Dependencies.Providers;
using DevToDev.Core.Internal.Backends;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Managers
{
	internal sealed class StateManager : IStateManager
	{
		private DeviceIdentifiersEntry activeDeviceIdentifiers;

		private ProjectEntry activeProject;

		private UserEntry activeUser;

		private string platformKey;

		private IDeviceProvider deviceProvider;

		public bool AreDeviceIdentifiersActive
		{
			get
			{
				return false;
			}
		}

		public bool IsProjectActive
		{
			get
			{
				return false;
			}
		}

		public bool IsUserActive
		{
			get
			{
				return false;
			}
		}

		public string PlatformKey
		{
			get
			{
				return null;
			}
		}

		public StateManager(IDeviceProvider deviceProvider)
		{
		}

		public void SetPlatformKey(string platformKey)
		{
		}

		public DeviceIdentifiersEntry GetActiveDeviceIdentifiers()
		{
			return null;
		}

		public void ActivateDeviceIdentifiers(DeviceIdentifiersEntry identifiers)
		{
		}

		public ProjectEntry GetActiveProject()
		{
			return null;
		}

		public void ActivateProject(ProjectEntry entry)
		{
		}

		public UserEntry GetActiveUser()
		{
			return null;
		}

		public Identifiers GetIdentifiers()
		{
			return null;
		}

		public Versions GetVersion()
		{
			return null;
		}

		public ExcludeEvents GetExclude()
		{
			return null;
		}

		public void ActivateUser(UserEntry entry)
		{
		}

		public BackendUserCard GetUserCard()
		{
			return null;
		}

		public string GetOsVersion()
		{
			return null;
		}

		public string GetLocale()
		{
			return null;
		}

		public long GetReportMemorySize()
		{
			return 0L;
		}

		public void ChangeValidStateOfDeviceIdentifiers(bool state)
		{
		}

		public void UpdateDeviceIdentifiers(long devtodevId, string crossplatformId, long devtodevIdTimeStamp)
		{
		}

		private void AssertThatProjectIsActive()
		{
		}

		private void AssertThatUserIsActive()
		{
		}

		private void AssertThatDeviceIdentifiersAreActive()
		{
		}
	}
}
