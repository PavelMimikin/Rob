using System;
using Game.Battle.Entities.Vehicles.Models;
using Models.Models.PositionModel;
using Models.Models.VehicleSuspensionSettings;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class VehicleSuspensionLimitCollisionUpdater : LODUpdater
	{
		private readonly VehicleSuspensionLimitCollisionModel _suspensionLimitCollision;

		private readonly VehicleAxleClientModel _forwardAxle;

		private readonly VehicleAxleClientModel _backwardAxle;

		private readonly VehicleSuspensionSettingsModel _suspensionSettings;

		private readonly IPositionModel _vehiclePosition;

		private readonly float _suspensionLimitCollisionThreshold;

		private readonly bool _enableDebug;

		public VehicleSuspensionLimitCollisionUpdater(VehicleSuspensionLimitCollisionModel suspensionLimitCollision, VehicleAxleClientModel forwardAxle, VehicleAxleClientModel backwardAxle, VehicleSuspensionSettingsModel suspensionSettings, IPositionModel vehiclePosition, float suspensionLimitCollisionThreshold, bool enableDebug = false)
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

		private ValueTuple<bool, bool> RecalculateSuspensionLimitCollisionState(bool prevLimitState)
		{
			return default(ValueTuple<bool, bool>);
		}
	}
}
