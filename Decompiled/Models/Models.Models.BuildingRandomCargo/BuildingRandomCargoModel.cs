using System.Numerics;
using Models.Data;
using Models.Models.BuildingCargoModel;
using Models.References.Cargo;

namespace Models.Models.BuildingRandomCargo;

public class BuildingRandomCargoModel : IBuildingCargoModel
{
	private readonly RandomCargoData _data;

	public LocationRandomCargoDescription Description { get; }

	public bool CanTake => false;

	public CargoDescription Cargo => null;

	public Vector3 Position => default;

	public BuildingRandomCargoModel(RandomCargoData data, LocationRandomCargoDescription description)
	{
	}

	public void Take()
	{
	}

	public void SetCargo(CargoDescription cargo)
	{
	}
}
