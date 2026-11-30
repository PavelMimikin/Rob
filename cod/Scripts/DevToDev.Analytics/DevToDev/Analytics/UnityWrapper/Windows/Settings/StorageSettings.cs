using System.Threading.Tasks;
using DevToDev.Core.External.Dependencies.Settings;

namespace DevToDev.Analytics.UnityWrapper.Windows.Settings
{
	internal class StorageSettings : IStorageSettings
	{
		public Task<bool> IsDatabaseExist(string appKey)
		{
			return null;
		}

		public string GetDatabasePath(string appKey)
		{
			return null;
		}

		public string GetDatabaseFolderPath(string appKey)
		{
			return null;
		}

		public Task<string> PrepareDatabaseConnectionString(string appKey)
		{
			return null;
		}
	}
}
