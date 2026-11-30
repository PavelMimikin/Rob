using System.Runtime.CompilerServices;
using Game.Battle.Entities.Car.CarSkidding.WheelSkidding;

namespace Game.Battle.Entities.Car.Models
{
	public class CarWheelModel
	{
		[CompilerGenerated]
		private readonly CarWheelSkiddingModel _003CSkiddingModel_003Ek__BackingField;

		public CarWheelSkiddingModel SkiddingModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSkiddingModel_003Ek__BackingField;
			}
		}

		public float Amplitude { get; set; }

		public float NoisePointer { get; set; }

		public float LastOffset { get; set; }
	}
}
