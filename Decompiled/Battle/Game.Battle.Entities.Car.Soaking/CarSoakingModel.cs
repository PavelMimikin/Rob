using Utils.Geometry;

namespace Game.Battle.Entities.Car.Soaking;

public class CarSoakingModel
{
	public bool Enabled { get; set; }

	public OrientedBoundingBoxData ViewOBB { get; }

	public CarSoakingModel(OrientedBoundingBoxData viewObb)
	{
	}
}
