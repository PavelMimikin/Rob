namespace DevToDev.Migration.Platform
{
	internal interface IPlatformStoragePathProvider
	{
		string GetStorageFullPath(string appKey);

		string GetStorageDirectory(string appKey);
	}
}
