using System.Collections;
using System.Collections.Generic;
using Models.Data.Car;
using Models.Models.CarTireFrictionSettings;
using Models.Models.CarWheelModel;
using Models.Models.VehicleSuspensionSettings;
using Models.References.Car;

namespace Models.Models.CarWheelsModel;

public class CarWheelsModel : ICarWheelsModel, IEnumerable<ICarWheelModel>, IEnumerable
{
	private readonly List<ICarWheelModel> _wheels;

	public int Count => 0;

	public ICarWheelModel this[int index] => null;

	public ICarWheelModel FlWheel => null;

	public ICarWheelModel FrWheel => null;

	public ICarWheelModel BlWheel => null;

	public ICarWheelModel BrWheel => null;

	public CarWheelsModel(CarData data, CarDescription carDescription, VehicleSuspensionSettingsModel suspensionSettingsModel, CarTireFrictionSettingsModel frictionSettingsModel)
	{
	}

	public IEnumerator<ICarWheelModel> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
