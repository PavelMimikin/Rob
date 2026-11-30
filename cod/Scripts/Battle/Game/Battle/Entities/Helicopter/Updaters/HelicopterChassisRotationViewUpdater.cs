using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.Entities.Vehicles.Models;
using Game.Battle.EntityModel.Helicopter.Views;
using Game.Battle.Prediction.Models;
using Models.Models.HelicopterWheels;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;
using UnityEngine;

namespace Game.Battle.Entities.Helicopter.Updaters
{
	public class HelicopterChassisRotationViewUpdater : IUpdater
	{
		private readonly HelicopterWheelsModel _wheelsServerModel;

		private readonly HelicopterChassisView _leftChassisView;

		private readonly HelicopterChassisView _rightChassisView;

		private readonly VehiclePhysicsDataModel _physicsDataModel;

		private readonly TimelineTimeOffsetModel _timelineTimeOffset;

		private readonly TimelineSnapshotsData<HelicopterTimelineData> _timelineSnapshots;

		private readonly TimelineExtrapolationsData<HelicopterTimelineData> _timelineExtrapolations;

		private readonly float[] _floatData;

		public HelicopterChassisRotationViewUpdater(HelicopterWheelsModel wheelsServerModel, HelicopterChassisView leftChassisView, HelicopterChassisView rightChassisView, VehiclePhysicsDataModel physicsDataModel, TimelineTimeOffsetModel timelineTimeOffset, TimelineSnapshotsData<HelicopterTimelineData> timelineSnapshots, TimelineExtrapolationsData<HelicopterTimelineData> timelineExtrapolations)
		{
		}

		public void Update()
		{
		}

		private float CalculateChassisRotation(float forwardSpringLength, float backwardSpringLength, [In][IsReadOnly] ref Vector3 chassisLinkPoint, [In][IsReadOnly] ref Vector3 chassisBottomPoint, float oldRotation, bool inverseRotation)
		{
			return 0f;
		}
	}
}
