using System.Runtime.CompilerServices;
using Game.Battle.Entities.Vehicles.Models;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;

namespace Game.Battle.Entities.Car.Models
{
	public class CarClientData
	{
		private readonly CarWheelClientData[] _wheels;

		[CompilerGenerated]
		private readonly VehiclePhysicsDataModel _003CPhysicsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarDriveInputModel _003CDriveInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarHandBrakeInputModel _003CHandBrakeInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarBurnoutInputModel _003CBurnoutInput_003Ek__BackingField;

		public float SteeringAngle;

		[CompilerGenerated]
		private readonly CarWheelClientData _003CFlWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelClientData _003CFrWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelClientData _003CBlWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelClientData _003CBrWheel_003Ek__BackingField;

		public bool IsBurnout;

		public bool IsWarped;

		public VehiclePhysicsDataModel PhysicsData
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsData_003Ek__BackingField;
			}
		}

		public CarDriveInputModel DriveInput
		{
			[CompilerGenerated]
			get
			{
				return _003CDriveInput_003Ek__BackingField;
			}
		}

		public CarHandBrakeInputModel HandBrakeInput
		{
			[CompilerGenerated]
			get
			{
				return _003CHandBrakeInput_003Ek__BackingField;
			}
		}

		public CarBurnoutInputModel BurnoutInput
		{
			[CompilerGenerated]
			get
			{
				return _003CBurnoutInput_003Ek__BackingField;
			}
		}

		public CarWheelClientData FlWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CFlWheel_003Ek__BackingField;
			}
		}

		public CarWheelClientData FrWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CFrWheel_003Ek__BackingField;
			}
		}

		public CarWheelClientData BlWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlWheel_003Ek__BackingField;
			}
		}

		public CarWheelClientData BrWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CBrWheel_003Ek__BackingField;
			}
		}

		public CarWheelClientData GetWheel(int index)
		{
			return null;
		}
	}
}
