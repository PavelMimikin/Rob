using Newtonsoft.Json;

namespace DevToDev.Analytics.Storages
{
	internal static class GenericStorageExtensions
	{
		private static readonly JsonSerializerSettings Settings;

		public static void SaveObject<T>(this IGenericStorage storage, string appKey, string userId, T obj)
		{
		}

		public static T LoadObject<T>(this IGenericStorage storage, string folderName, string fileName)
		{
			return default(T);
		}
	}
}
