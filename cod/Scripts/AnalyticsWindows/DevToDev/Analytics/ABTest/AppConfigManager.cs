using DevToDev.Analytics.Storages;
using DevToDev.Analytics.Storages.Data;

namespace DevToDev.Analytics.ABTest
{
	internal static class AppConfigManager
	{
		private static readonly IGenericStorage configStorage;

		private const string DefaultAPP_CONFIG_FILE_NAME = "appData.json";

		public static void Save(AppConfigRecord record)
		{
		}

		public static AppConfigRecord Load()
		{
			return null;
		}

		public static void ChangeUserCounting(bool userCounting)
		{
		}
	}
}
