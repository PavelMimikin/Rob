using Models.References.Vehicle.Seat;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class VehicleAnimationView : MonoBehaviour
	{
		[SerializeField]
		private Seat _seat0;

		[SerializeField]
		private Seat _seat1;

		[SerializeField]
		private Seat _seat2;

		[SerializeField]
		private Seat _seat3;

		[SerializeField]
		private Seat _seat4;

		[SerializeField]
		private Seat _seat5;

		[SerializeField]
		private Transform _steeringWheel;

		[SerializeField]
		private float _maxSteeringWheelAngle;

		[SerializeField]
		private bool _inverseAngle;

		private Vector3 _localEulerAngles;

		[field: SerializeField]
		public DriverSeat DriverSeat { get; private set; }

		private void Awake()
		{
		}

		public void SetSteeringWheelRelativeAngle(float angleT)
		{
		}

		public Seat GetSeat(VehicleSeatSlotDescription slot)
		{
			return default(Seat);
		}
	}
}
