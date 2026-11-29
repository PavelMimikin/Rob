using Framework.Replication.Data.Primitive;
using Models.References.Vehicle;

namespace Models.Models.BattleCharacterLocationVehicle;

public class BattleCharacterLocationVehicleModel
{
	private readonly IPrimitiveData<VehicleTypeDescription> _vehicleType;

	public bool HasVehicle => false;

	public VehicleTypeDescription VehicleType => null;

	public BattleCharacterLocationVehicleModel(IPrimitiveData<VehicleTypeDescription> vehicleType)
	{
	}

	public void Set(VehicleTypeDescription vehicleType)
	{
	}

	public void Unset()
	{
	}
}
