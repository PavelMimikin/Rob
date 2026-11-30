using System.Collections.Generic;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Models.Data.Settlement;
using Models.References.SettlementDatabaseEntity;

namespace Models.Utils.Extensions
{
	public static class SettlementDatabaseEntitiesExtensions
	{
		private static HashSet<string> _keys;

		public static TData GetDatabaseData<TData>(DictionaryData<string, TData> entitiesData, string databaseId) where TData : IData
		{
			return default(TData);
		}

		public static TData GetDatabaseData<TData>(DictionaryData<string, TData> entitiesData, string databaseId, out bool isNewData) where TData : IData
		{
			isNewData = default(bool);
			return default(TData);
		}

		public static void RemoveUnusedData<TData>(DictionaryData<string, TData> entitiesData, IEnumerable<string> referencesKeys) where TData : IData
		{
		}

		public static void RemoveUnusedData(SettlementDatabaseEntitiesData data, SettlementDatabaseEntitiesDescription references)
		{
		}
	}
}
