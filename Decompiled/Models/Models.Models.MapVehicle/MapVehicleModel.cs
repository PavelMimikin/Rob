using Models.Data.Vehicle;
using Models.Models.BattleEntityId;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleMapTransform;
using Models.References.Vehicle;

namespace Models.Models.MapVehicle;

public class MapVehicleModel
{
	public BattleEntityIdModel EntityId { get; }

	public VehicleMapTransformModel MapTransform { get; }

	public IPrimitiveModel<VehicleTypeDescription> VehicleType { get; }

	public MapVehicleModel(MapVehicleData mapVehicleData)
	{
	}
}
