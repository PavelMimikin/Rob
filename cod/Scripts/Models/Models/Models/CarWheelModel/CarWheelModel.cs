using System.Runtime.CompilerServices;
using Models.Data.Car;
using Models.Models.CarTireFrictionSettings;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Car.Wheel;
using Models.Models.VehicleSuspensionSettings;
using Models.Models.VehicleWheelSlipAngle;
using Models.Models.VehicleWheelSlipRatio;
using Models.Models.VehicleWheelSpring;
using Models.References.Vehicle;

namespace Models.Models.CarWheelModel
{
	public class CarWheelModel : ICarWheelModel
	{
		[CompilerGenerated]
		private readonly VehicleWheelDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleWheelSpringModel _003CSpringLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsTouchGround_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<byte> _003CGroundSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleWheelSlipRatioModel _003CSlipRatio_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleWheelSlipAngleModel _003CSlipAngle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelTickDataModel _003CTickData_003Ek__BackingField;

		public VehicleWheelDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public VehicleWheelSpringModel SpringLength
		{
			[CompilerGenerated]
			get
			{
				return _003CSpringLength_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsTouchGround
		{
			[CompilerGenerated]
			get
			{
				return _003CIsTouchGround_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<byte> GroundSurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CGroundSurfaceType_003Ek__BackingField;
			}
		}

		public VehicleWheelSlipRatioModel SlipRatio
		{
			[CompilerGenerated]
			get
			{
				return _003CSlipRatio_003Ek__BackingField;
			}
		}

		public VehicleWheelSlipAngleModel SlipAngle
		{
			[CompilerGenerated]
			get
			{
				return _003CSlipAngle_003Ek__BackingField;
			}
		}

		public CarWheelTickDataModel TickData
		{
			[CompilerGenerated]
			get
			{
				return _003CTickData_003Ek__BackingField;
			}
		}

		public CarWheelModel(CarWheelData data, VehicleWheelDescription description, VehicleSuspensionSettingsModel suspensionSettingsModel, CarTireFrictionSettingsModel frictionSettingsModel)
		{
		}
	}
}
