using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Dependencies.Database;
using DevToDev.Core.External.Dependencies.Settings;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Storages.Database;
using Mono.Data.Sqlite;

namespace DevToDev.Core.MicrosoftDataSQLite
{
	internal class Database : IDatabase, IReleasable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Database _003C_003E4__this;

			public string appKey;

			private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private IStorageSettings storageSettings;

		private SqliteConnection connection;

		public bool IsInitialized { get; private set; }

		public Database(IStorageSettings storageSettings)
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__7))]
		public Task Initialize(string appKey)
		{
			return null;
		}

		public void Release()
		{
		}

		public IRecordsReader SelectAllRecords(string tableName)
		{
			return null;
		}

		public IRecordsReader SelectRecordsByIdentifiers(string tableName, params long[] identifiers)
		{
			return null;
		}

		public IRecordsReader SelectRecordsByColumnsEquality(string tableName, Dictionary<string, object> parameters)
		{
			return null;
		}

		public long InsertRecord(string tableName, IReadOnlyDictionary<string, object> parameters)
		{
			return 0L;
		}

		public bool UpdateRecord(string tableName, long identifier, IReadOnlyDictionary<string, object> parameters)
		{
			return false;
		}

		public bool DeleteRecord(string tableName, long identifier)
		{
			return false;
		}

		public long GetSchemaVersion()
		{
			return 0L;
		}

		public void SetSchemaVersion(long version)
		{
		}

		public void ExecuteNonQueryCommand(string commandText)
		{
		}
	}
}
