using System.Collections;
using System.Collections.Generic;
using Models.Models.CarWheelModel;

namespace Models.Models.CarWheelsModel
{
	public interface ICarWheelsModel : IEnumerable<ICarWheelModel>, IEnumerable
	{
		int Count { get; }

		ICarWheelModel this[int index] { get; }

		ICarWheelModel FlWheel { get; }

		ICarWheelModel FrWheel { get; }

		ICarWheelModel BlWheel { get; }

		ICarWheelModel BrWheel { get; }
	}
}
