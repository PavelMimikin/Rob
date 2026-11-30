using System.Collections.Generic;
using DevToDev.Analytics.Storages;
using DevToDev.Analytics.Storages.Data;

namespace DevToDev.Analytics.ABTest
{
	internal static class RemoteConfigManager
	{
		private static readonly IGenericStorage configStorage;

		private const string ACTIVE_PREFIX = "DTD_Active_";

		private const string TEST_SUFFIX = "_test";

		private const string FILE_TYPE = ".json";

		private static RemoteConfigRecord cachedRemoteConfigRecord;

		public static void Save(RemoteConfigRecord record)
		{
		}

		public static void ApplyConfig(string userId)
		{
		}

		public static void InactivateConfig(string userId)
		{
		}

		private static void InactivateOne(string folderPath, string activeName, string newName)
		{
		}

		public static void LoadActiveConfig(string userId)
		{
		}

		public static void LoadUserConfig(string userId)
		{
		}

		private static void ApplyMain(RemoteConfigRecord record)
		{
		}

		private static void ApplyTest(RemoteConfigRecord record)
		{
		}

		private static Dictionary<string, DTDRemoteConfigValue> ParseDict(string json)
		{
			return null;
		}

		public static void ChangeCountingType(bool userCounting)
		{
		}

		public static void RenameUser(string oldUserId, string newUserId)
		{
		}

		public static void DeleteActiveConfig(string userId)
		{
		}

		public static void DeleteTestExperimentFile(string userId)
		{
		}

		public static void Reset()
		{
		}

		private static string MainFileName(string userId)
		{
			return null;
		}

		private static string TestFileName(string userId)
		{
			return null;
		}

		private static string ActiveMainFileName(string userId)
		{
			return null;
		}

		private static string ActiveTestFileName(string userId)
		{
			return null;
		}

		private static void TryPromote(string source, string target)
		{
		}

		private static void TryDelete(string path)
		{
		}

		private static void TryRename(string oldPath, string newPath)
		{
		}
	}
}
