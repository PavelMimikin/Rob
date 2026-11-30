namespace DevToDev.Analytics.Storages
{
	internal interface IGenericStorage
	{
		void Save(string folderName, string fileName, byte[] data);

		byte[] Load(string folderName, string fileName);

		string GetFolderPath(string appKey);
	}
}
