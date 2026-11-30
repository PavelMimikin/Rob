namespace DevToDev.Migration.Platform.WSA
{
	internal class StoragePathProvider : IPlatformStoragePathProvider
	{
		private readonly string unityDataPath;

		private const string STORAGE_NAME = "usersStorage.dat";

		private const string DIRECTORY_NAME = "devtodev";

		public StoragePathProvider(string unityDataPath)
		{
		}

		public string GetStorageFullPath(string appKey)
		{
			return null;
		}

		public string GetStorageDirectory(string appKey)
		{
			return null;
		}
	}
}
