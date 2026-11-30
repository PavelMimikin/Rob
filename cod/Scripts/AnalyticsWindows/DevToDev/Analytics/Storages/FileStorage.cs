using System.Collections.Generic;

namespace DevToDev.Analytics.Storages
{
	internal class FileStorage : IGenericStorage
	{
		private static readonly object globalLock;

		private static readonly Dictionary<string, object> fileLocks;

		private static object GetLock(string filePath)
		{
			return null;
		}

		public void Save(string folderName, string fileName, byte[] data)
		{
		}

		public byte[] Load(string folderName, string fileName)
		{
			return null;
		}

		public string GetFolderPath(string appKey)
		{
			return null;
		}

		private string GetFilePath(string appKey, string userId)
		{
			return null;
		}
	}
}
