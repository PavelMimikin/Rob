using System.Collections;
using System.Collections.Generic;
using Models.Data.Helicopter;
using Models.Models.HelicopterWheel;
using Models.Models.VehicleSuspensionSettings;
using Models.References.Helicopter;

namespace Models.Models.HelicopterWheels;

public class HelicopterWheelsModel : IEnumerable<HelicopterWheelModel>, IEnumerable
{
	private readonly List<HelicopterWheelModel> _wheels;

	public int Count => 0;

	public HelicopterWheelModel this[int index] => null;

	public HelicopterWheelModel FlWheel => null;

	public HelicopterWheelModel FrWheel => null;

	public HelicopterWheelModel BlWheel => null;

	public HelicopterWheelModel BrWheel => null;

	public HelicopterWheelsModel(HelicopterData data, HelicopterDescription helicopterDescription, VehicleSuspensionSettingsModel settings)
	{
	}

	public IEnumerator<HelicopterWheelModel> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
