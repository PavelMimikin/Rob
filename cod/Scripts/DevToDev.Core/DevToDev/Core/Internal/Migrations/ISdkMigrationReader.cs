using System.Threading.Tasks;

namespace DevToDev.Core.Internal.Migrations
{
	internal interface ISdkMigrationReader
	{
		Task<bool> IsReadyToRead(string appKey);

		Task<DeviceMigrationData> TryRead(string appKey);
	}
}
