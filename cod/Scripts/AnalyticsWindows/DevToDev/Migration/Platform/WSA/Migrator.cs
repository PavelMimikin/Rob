using DevToDev.Migration.Helpers;

namespace DevToDev.Migration.Platform.WSA
{
	internal class Migrator : IPlatformMigrator
	{
		private readonly IPlatformStoragePathProvider pathProvider;

		private readonly IUserStorageReader reader;

		private readonly IStorageWriter writer;

		private readonly IUnPacker unPacker;

		private readonly IPlatformStorageProvider storageProvider;

		public Migrator(IPlatformStoragePathProvider pathProvider, IUserStorageReader reader, IStorageWriter writer, IUnPacker unPacker, IPlatformStorageProvider storageProvider)
		{
		}

		public void Migrate(string appKey)
		{
		}
	}
}
