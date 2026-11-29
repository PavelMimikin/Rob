using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Car;

namespace Models.Data.Vehicle;

public class CharacterChangedCarUpgradesData : CompositeData
{
	public CarUpgradesSlotsData CarUpgradesSlots { get; }

	public IPrimitiveData<bool> HasChanges { get; }
}
