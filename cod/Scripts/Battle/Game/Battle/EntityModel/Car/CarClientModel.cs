using System.Numerics;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Car.Wheel;
using Models.Models.Car;
using Models.References.Car;

namespace Game.Battle.EntityModel.Car
{
	public class CarClientModel : VehicleClientModel
	{
		private readonly CarModel _serverModel;

		[CompilerGenerated]
		private readonly CarClientData _003CClientData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarAxleClientModel _003CForwardAxle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarAxleClientModel _003CBackwardAxle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarEngineModel _003CCarEngineModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarWheelsModel _003CWheelsModel_003Ek__BackingField;

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public CarClientData ClientData
		{
			[CompilerGenerated]
			get
			{
				return _003CClientData_003Ek__BackingField;
			}
		}

		public bool IsPlayerInsideCar { get; set; }

		public CarAxleClientModel ForwardAxle
		{
			[CompilerGenerated]
			get
			{
				return _003CForwardAxle_003Ek__BackingField;
			}
		}

		public CarAxleClientModel BackwardAxle
		{
			[CompilerGenerated]
			get
			{
				return _003CBackwardAxle_003Ek__BackingField;
			}
		}

		public CarEngineModel CarEngineModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCarEngineModel_003Ek__BackingField;
			}
		}

		public CarDescription Description
		{
			get
			{
				return null;
			}
		}

		public bool IsSirenModelEnabled
		{
			get
			{
				return false;
			}
		}

		public float Speed { get; set; }

		public Vector3 PreviousPosition { get; set; }

		public long PreviousPositionTs { get; set; }

		public Vector3 Velocity { get; set; }

		public CarWheelsModel WheelsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelsModel_003Ek__BackingField;
			}
		}

		public CarClientModel(CarModel serverModel)
		{
		}

		public bool IsCarOnGroundByServerData()
		{
			return false;
		}

		public bool IsCarOnGroundByClientData()
		{
			return false;
		}
	}
}
