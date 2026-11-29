using Game.Battle.Entities.Car.CarSkidding.WheelSkidding;

namespace Game.Battle.Entities.Car.Models;

public class CarWheelModel
{
	public CarWheelSkiddingModel SkiddingModel { get; }

	public float Amplitude { get; set; }

	public float NoisePointer { get; set; }

	public float LastOffset { get; set; }
}
