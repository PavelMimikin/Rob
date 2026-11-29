using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.SimpleDotPhysicsSourceModel;
using Models.Models.SimpleDotPhysicsStateModel;
using Models.Models.TransformModel;
using Models.References.Cargo;

namespace Models.Models.Cargo;

public class CargoModel
{
	private readonly IPrimitiveData<int> _rySector;

	public int Id { get; }

	public IPrimitiveModel<int> SpawnTickIndex { get; }

	public CargoDescription Description { get; }

	public ITransformModel Transform { get; }

	public IPositionModel InteractPositionModel { get; }

	public int RySector
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ISimpleDotPhysicsSourceModel PhysicsSource { get; }

	public ISimpleDotPhysicsStateModel PhysicsState { get; }

	public PhysicsAwakeObserverModel PhysicsAwakeObserver { get; }

	public IPrimitiveModel<int> CumulativePoints { get; }

	public CargoModel(int id, CargoDroppedData data)
	{
	}
}
