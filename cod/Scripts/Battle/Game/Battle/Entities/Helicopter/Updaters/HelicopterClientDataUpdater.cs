using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Helicopter.Models;
using Game.Battle.Prediction.Models;
using Models.Models.Helicopter;
using Models.Models.VehicleTransform;
using Models.Models.Velocity;
using Models.Timeline.Data.Entity;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterClientDataUpdater : IUpdater
	{
		private readonly HelicopterModel _serverModel;

		private readonly HelicopterClientData _clientData;

		private readonly EntityDeadReckoningModel _deadReckoningModel;

		private readonly TimelineTimeOffsetModel _timeOffsetModel;

		public HelicopterClientDataUpdater(HelicopterModel serverModel, HelicopterClientData clientData, EntityDeadReckoningModel deadReckoningModel, TimelineTimeOffsetModel timeOffsetModel)
		{
		}

		public void Update()
		{
		}

		private void UpdatePhysicsDataFromDeadReckoning(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, EntityDeadReckoningModel deadReckoningModel)
		{
		}

		private void UpdatePhysicsDataFromTimeline(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, [In][IsReadOnly] ref HelicopterTimelineData timelineData)
		{
		}

		private void UpdatePhysicsDataFromServer(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, VelocityModel serverLinearVelocity, VelocityModel serverAngularVelocity)
		{
		}

		private void UpdatePhysicsData(VehiclePhysicsDataModel physicsDataModel, VehicleTransformModel serverTransformModel, [In][IsReadOnly] ref Vector3 centerOfMassPosition, [In][IsReadOnly] ref Quaternion centerOfMassOrientation, [In][IsReadOnly] ref Vector3 linearVelocity, [In][IsReadOnly] ref Vector3 angularVelocity)
		{
		}
	}
}
