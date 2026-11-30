using DevToDev.Migration.Helpers;
using DevToDev.Migration.Platform;

namespace DevToDev.Migration
{
	internal abstract class Migrator
	{
		protected readonly IUserStorageReader UserStorageReader;

		protected readonly IUnPacker UnPacker;

		protected IPlatformStoragePathProvider UserStoragePathProvider;

		protected IPlatformStorageProvider PlatformStorageProvider;

		protected IPlatformMigrator PlatformMigrator;

		public void Migrate(string appKey)
		{
		}
	}
}
