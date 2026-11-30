namespace DevToDev.Migration.Platform
{
	internal interface IUserStorageReader
	{
		UserStorageMigrationData Read(string json);
	}
}
