using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Loot;

public class PlotLootData : CompositeData
{
	public IPrimitiveData<long> RemoveTs { get; }

	public IPrimitiveData<float> X { get; }

	public IPrimitiveData<float> Y { get; }

	public IPrimitiveData<float> Z { get; }

	public IPrimitiveData<bool> HasCargo { get; }

	public PlotLootData()
	{
	}

	public PlotLootData(IPrimitiveData<long> removeTs)
	{
	}
}
