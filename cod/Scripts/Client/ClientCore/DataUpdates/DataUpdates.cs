using System;
using System.Collections.Generic;
using ClientCore.DataUpdate;
using Framework.Replication.Data;

namespace ClientCore.DataUpdates
{
	public class DataUpdates : IDataUpdates
	{
		private readonly Queue<ValueTuple<long, IDataUpdate>> _dataUpdates;

		public void Add(long tickIndex, IDataUpdate dataUpdate)
		{
		}

		public void Apply(IData data, long tickIndex)
		{
		}

		public void Clear()
		{
		}
	}
}
