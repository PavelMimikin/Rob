using System;
using Core;
using Framework.Core.Identified;
using Models.References.Vehicle.Seat;
using UnityEngine;

namespace Game.Battle.EntityModel.Vehicles
{
	[Serializable]
	public class VehicleSeatTypeViewDescription : IIdentified
	{
		[SerializeField]
		private int _driverSittingInVehicleAnimationIndex;

		[SerializeField]
		private int _leftSidePassengerSittingInVehicleAnimationIndex;

		[SerializeField]
		private int _rightSidePassengerSittingInVehicleAnimationIndex;

		[field: SerializeField]
		public IdentifiedProperty<VehicleSeatTypeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public int GetSitIndexByType(int seatType)
		{
			return 0;
		}
	}
}
