using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.CarWheelModel;
using Models.Models.CarWheelsModel;

namespace Game.Battle.Entities.Car.Models
{
	public class CarWheelsModel
	{
		public readonly CarWheelModel[] ClientWheels;

		public readonly ICarWheelModel[] ServerWheels;

		[CompilerGenerated]
		private readonly CarWheelModel _003CFlWheelModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelModel _003CFrWheelModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelModel _003CBlWheelModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelModel _003CBrWheelModel_003Ek__BackingField;

		private readonly Dictionary<ICarWheelModel, CarWheelModel> _wheels;

		public CarWheelModel FlWheelModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFlWheelModel_003Ek__BackingField;
			}
		}

		public CarWheelModel FrWheelModel
		{
			[CompilerGenerated]
			get
			{
				return _003CFrWheelModel_003Ek__BackingField;
			}
		}

		public CarWheelModel BlWheelModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlWheelModel_003Ek__BackingField;
			}
		}

		public CarWheelModel BrWheelModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBrWheelModel_003Ek__BackingField;
			}
		}

		public CarWheelsModel(ICarWheelsModel serverModelWheels)
		{
		}

		public CarWheelModel GetClientByServer(ICarWheelModel model)
		{
			return null;
		}
	}
}
