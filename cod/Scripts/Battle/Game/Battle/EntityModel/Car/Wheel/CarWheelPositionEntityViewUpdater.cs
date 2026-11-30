using System;
using Game.Battle.Entities.Car;
using UnityEngine;

namespace Game.Battle.EntityModel.Car.Wheel
{
	public class CarWheelPositionEntityViewUpdater : LODUpdater
	{
		private readonly CarClientModel _clientModel;

		private readonly CarEntityView _view;

		public CarWheelPositionEntityViewUpdater(CarClientModel clientModel, CarEntityView view)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private ValueTuple<Quaternion, Quaternion> CalculateWheelAndBrakeSupportOrientation(CarAxleClientModel axle, bool isLeft)
		{
			return default(ValueTuple<Quaternion, Quaternion>);
		}
	}
}
