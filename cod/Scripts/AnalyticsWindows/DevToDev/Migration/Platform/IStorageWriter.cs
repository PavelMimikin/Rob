namespace DevToDev.Migration.Platform
{
	internal interface IStorageWriter
	{
		void Write(string outputPath, UserStorageMigrationData data);
	}
}
