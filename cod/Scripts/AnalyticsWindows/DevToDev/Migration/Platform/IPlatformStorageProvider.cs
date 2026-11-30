namespace DevToDev.Migration.Platform
{
	internal interface IPlatformStorageProvider
	{
		byte[] GetStorageBytes(string path);
	}
}
