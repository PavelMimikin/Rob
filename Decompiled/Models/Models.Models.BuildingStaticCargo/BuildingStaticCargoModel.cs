using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.Models.BuildingCargoModel;
using Models.References.Cargo;

namespace Models.Models.BuildingStaticCargo;

public class BuildingStaticCargoModel : IBuildingCargoModel
{
	private readonly IPrimitiveData<bool> _isTaken;

	public LocationStaticCargoDescription Description { get; }

	public bool CanTake => false;

	public CargoDescription Cargo => null;

	public Vector3 Position => default;

	public BuildingStaticCargoModel(IPrimitiveData<bool> isTaken, LocationStaticCargoDescription description)
	{
	}

	public void Take()
	{
	}

	public void Reset()
	{
	}
}
