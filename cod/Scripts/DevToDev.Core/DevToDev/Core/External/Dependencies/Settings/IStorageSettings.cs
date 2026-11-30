using System.Threading.Tasks;

namespace DevToDev.Core.External.Dependencies.Settings
{
	internal interface IStorageSettings
	{
		Task<bool> IsDatabaseExist(string appKey);

		string GetDatabasePath(string appKey);

		string GetDatabaseFolderPath(string appKey);

		Task<string> PrepareDatabaseConnectionString(string appKey);
	}
}
