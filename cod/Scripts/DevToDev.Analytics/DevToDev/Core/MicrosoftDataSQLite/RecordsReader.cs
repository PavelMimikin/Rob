using System;
using System.Collections.Generic;
using DevToDev.Core.Internal.Storages.Database;
using Mono.Data.Sqlite;

namespace DevToDev.Core.MicrosoftDataSQLite
{
	internal class RecordsReader : IRecordsReader, IDisposable
	{
		private readonly SqliteCommand command;

		private readonly SqliteDataReader reader;

		public RecordsReader(SqliteCommand command, SqliteDataReader reader)
		{
		}

		public void Dispose()
		{
		}

		public bool ReadNext()
		{
			return false;
		}

		public Dictionary<string, object> GetData()
		{
			return null;
		}
	}
}
