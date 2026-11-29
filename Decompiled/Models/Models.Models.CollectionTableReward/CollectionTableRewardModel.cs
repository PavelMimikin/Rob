using Framework.Replication.Data.Primitive;
using Models.References.Cargo;

namespace Models.Models.CollectionTableReward;

public class CollectionTableRewardModel
{
	private readonly IPrimitiveData<CargoDescription> _data;

	public bool HasCargo => false;

	public CargoDescription CargoDescription => null;

	public CollectionTableRewardModel(IPrimitiveData<CargoDescription> data)
	{
	}

	public void SetCargo(CargoDescription description)
	{
	}

	public void UnsetCargo()
	{
	}
}
