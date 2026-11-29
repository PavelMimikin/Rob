using System.Collections.Generic;
using Models.Models.CarWheelModel;
using Models.Models.CarWheelsModel;

namespace Game.Battle.Entities.Car.Models;

public class CarWheelsModel
{
	public readonly CarWheelModel[] ClientWheels;

	public readonly ICarWheelModel[] ServerWheels;

	private readonly Dictionary<ICarWheelModel, CarWheelModel> _wheels;

	public CarWheelModel FlWheelModel { get; }

	public CarWheelModel FrWheelModel { get; }

	public CarWheelModel BlWheelModel { get; }

	public CarWheelModel BrWheelModel { get; }

	public CarWheelsModel(ICarWheelsModel serverModelWheels)
	{
	}

	public CarWheelModel GetClientByServer(ICarWheelModel model)
	{
		return null;
	}
}
