using System.Collections.Generic;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Storages.Database;

namespace DevToDev.Core.External.Dependencies.Database
{
	internal interface IDatabase : IReleasable
	{
		bool IsInitialized { get; }

		Task Initialize(string appKey);

		IRecordsReader SelectAllRecords(string tableName);

		IRecordsReader SelectRecordsByIdentifiers(string tableName, params long[] identifiers);

		IRecordsReader SelectRecordsByColumnsEquality(string tableName, Dictionary<string, object> parameters);

		long InsertRecord(string tableName, IReadOnlyDictionary<string, object> parameters);

		bool UpdateRecord(string tableName, long identifier, IReadOnlyDictionary<string, object> parameters);

		bool DeleteRecord(string tableName, long identifier);

		long GetSchemaVersion();

		void SetSchemaVersion(long version);

		void ExecuteNonQueryCommand(string commandText);
	}
}
