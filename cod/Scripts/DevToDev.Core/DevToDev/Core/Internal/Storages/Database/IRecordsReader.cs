using System;
using System.Collections.Generic;

namespace DevToDev.Core.Internal.Storages.Database
{
	internal interface IRecordsReader : IDisposable
	{
		bool ReadNext();

		Dictionary<string, object> GetData();
	}
}
