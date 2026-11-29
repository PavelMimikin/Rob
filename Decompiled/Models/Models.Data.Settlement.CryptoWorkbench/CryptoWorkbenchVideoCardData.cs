using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CryptoFarm;

namespace Models.Data.Settlement.CryptoWorkbench;

public class CryptoWorkbenchVideoCardData : CompositeData
{
	public ReferenceData<VideoCardDescription> Description { get; }

	public IPrimitiveData<int> Durability { get; }
}
