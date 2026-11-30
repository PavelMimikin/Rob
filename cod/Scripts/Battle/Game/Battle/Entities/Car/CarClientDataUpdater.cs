using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.DataModel;
using ClientCore.Time;
using Core.Updater;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.Prediction.Models;
using Models.Models.Car;
using Models.Models.CarBurnoutInput;
using Models.Models.CarDriveInput;
using Models.Models.CarHandBrakeInput;
using Models.Models.CarSteering;
using Models.Models.CarWheelModel;
using Models.Models.CarWheelsModel;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleTransform;
using Models.Models.Velocity;
using Models.References.Car;
using Models.References.Vehicle;
using Models.Timeline.Data.Entity;

namespace Game.Battle.Entities.Car
{
	public class CarClientDataUpdater : IUpdater
	{
		private readonly CarModel _serverModel;

		private readonly CarClientData _clientData;

		private readonly EntityDeadReckoningModel _deadReckoningModel;

		private readonly TimelineTimeOffsetModel _timeOffsetModel;

		private readonly TimeModel _time;

		private readonly IDataModel _dataModel;

		public CarClientDataUpdater(CarModel serverModel, CarClientData clientData, EntityDeadReckoningModel deadReckoningModel, TimelineTimeOffsetModel timeOffsetModel, TimeModel time, IDataModel dataModel)
		{
		}

		public void Update()
		{
		}

		private void UpdatePhysicsDataFromDeadReckoning(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, EntityDeadReckoningModel deadReckoningModel)
		{
		}

		private void UpdatePhysicsDataFromTimeline(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, [In][IsReadOnly] ref CarTimelineSubTickData timelineSubTickData)
		{
		}

		private void UpdatePhysicsDataFromServer(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, VelocityModel serverLinearVelocity, VelocityModel serverAngularVelocity)
		{
		}

		private void UpdatePhysicsData(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, [In][IsReadOnly] ref Vector3 centerOfMassPosition, [In][IsReadOnly] ref Quaternion centerOfMassOrientation, [In][IsReadOnly] ref Vector3 linearVelocity, [In][IsReadOnly] ref Vector3 angularVelocity)
		{
		}

		private void UpdateInputDataFromServer(CarDescription description, CarDriveInputModel driveInput, CarHandBrakeInputModel handBrakeInput, CarBurnoutInputModel burnoutInput, VehiclePhysicsDataModel physicsDataModel, IPrimitiveModel<CarMoveInputDescription> serverMoveInput, IPrimitiveModel<bool> serverHandBrake)
		{
		}

		private void UpdateSteeringFromTimeline(CarClientData clientData, [In][IsReadOnly] ref CarTimelineTickData timelineTickData)
		{
		}

		private void UpdateSteeringFromServer(CarClientData clientData, CarSteeringModel steering)
		{
		}

		private void UpdateBurnoutFromTimeline(CarClientData clientData, [In][IsReadOnly] ref CarTimelineTickData timelineTickData)
		{
		}

		private void UpdateBurnoutFromServer(CarClientData clientData, IPrimitiveModel<bool> burnout)
		{
		}

		private void UpdateBurnout(CarClientData clientData, bool isBurnout)
		{
		}

		private void UpdateWheelsStateFromTimeline(CarClientData clientData, [In][IsReadOnly] ref CarTimelineTickData timelineTickData, ICarWheelsModel serverWheels)
		{
		}

		private void UpdateWheelsStateFromServer(CarClientData clientData, ICarWheelsModel serverWheels)
		{
		}

		private void UpdateWheelStateFromTimeline(CarWheelClientData clientData, [In][IsReadOnly] ref CarWheelTimelineTickData timelineTickData, VehicleWheelDescription wheelDescription)
		{
		}

		private void UpdateWheelStateFromServer(CarWheelClientData clientData, ICarWheelModel serverWheel)
		{
		}

		private void UpdateWarpedStateFromTimeline(CarClientData clientData, [In][IsReadOnly] ref CarTimelineTickData timelineTickData)
		{
		}

		private void UpdateWarpedStateFromServer(CarClientData clientData, IPrimitiveModel<bool> isWarped)
		{
		}

		private void UpdateWarpedState(CarClientData clientData, bool isWarped)
		{
		}
	}
}
