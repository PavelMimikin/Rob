using Models.Data.VehicleLoot;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.SimpleDotPhysicsSourceModel;
using Models.Models.SimpleDotPhysicsStateModel;
using Models.Models.TransformModel;

namespace Models.Models.VehicleLootModel;

public class VehicleLootModel : IVehicleLootModel
{
	public int Id { get; }

	public IPrimitiveModel<int> SpawnTickIndex { get; }

	public ITransformModel Transform { get; }

	public IPositionModel InteractPositionModel { get; }

	public bool LootChanged { get; set; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public ISimpleDotPhysicsSourceModel PhysicsSource { get; }

	public ISimpleDotPhysicsStateModel PhysicsState { get; }

	public PhysicsAwakeObserverModel PhysicsAwakeObserver { get; }

	public VehicleLootModel(int id, VehicleLootData data)
	{
	}
}
