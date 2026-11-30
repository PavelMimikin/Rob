using Framework.Replication.Data;

namespace Framework.Replication.Provider.Data
{
	public delegate void DictionaryDataProviderAddedHandler<in TKey, in TValue>(TKey key, TValue data) where TValue : IData;
}
