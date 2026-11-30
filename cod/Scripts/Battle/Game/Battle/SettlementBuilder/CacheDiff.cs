using System;
using Framework.Replication.Data;

namespace Game.Battle.SettlementBuilder
{
	public static class CacheDiff
	{
		public static ValueTuple<bool, bool> Calculate<TValue, TData>(TValue cachedValue, TValue newValue, TData cachedData, TData newData) where TValue : class where TData : IData
		{
			return default(ValueTuple<bool, bool>);
		}
	}
}
