using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CryptoFarm;

namespace Models.Data.Settlement.CryptoWorkbench;

public class CryptoWorkbenchPublicData : CompositeData
{
	public IPrimitiveData<CryptoWorkbenchDescription> Description { get; }

	public IPrimitiveData<bool> IsActive { get; }

	public IPrimitiveData<bool> IsSlotsEmpty { get; }

	public CryptoWorkbenchPublicData()
	{
	}

	public CryptoWorkbenchPublicData(CryptoWorkbenchDatabaseData cryptoWorkbenchDatabaseData)
	{
	}
}
