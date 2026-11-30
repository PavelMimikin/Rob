using System.Collections;
using System.Collections.Generic;
using Models.Data.Helicopter;
using Models.Models.HelicopterWheel;
using Models.Models.VehicleSuspensionSettings;
using Models.References.Helicopter;

namespace Models.Models.HelicopterWheels
{
	public class HelicopterWheelsModel : IEnumerable<HelicopterWheelModel>, IEnumerable
	{
		private readonly List<HelicopterWheelModel> _wheels;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public HelicopterWheelModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public HelicopterWheelModel FlWheel
		{
			get
			{
				return null;
			}
		}

		public HelicopterWheelModel FrWheel
		{
			get
			{
				return null;
			}
		}

		public HelicopterWheelModel BlWheel
		{
			get
			{
				return null;
			}
		}

		public HelicopterWheelModel BrWheel
		{
			get
			{
				return null;
			}
		}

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
}
