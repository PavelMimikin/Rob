using Game.Battle.Entities.Vehicles.Models;
using UnityEngine;

namespace Game.Battle.EntityModel.Car.Wheel
{
	public class CarAxleClientModel : VehicleAxleClientModel
	{
		public Vector3 LeftLinkPosition { get; set; }

		public Vector3 RightLinkPosition { get; set; }

		public Vector3 LeftWheelPosition { get; set; }

		public Vector3 RightWheelPosition { get; set; }

		public Quaternion BaseOrientation { get; set; }

		public Quaternion SteeringOrientation { get; set; }

		public Quaternion RollOrientation { get; set; }

		public Quaternion LeftCamberOrientation { get; set; }

		public Quaternion RightCamberOrientation { get; set; }

		public Vector3 WorldWheelForward { get; set; }

		public bool Blocked { get; set; }

		public bool Slipping { get; set; }

		public bool InAir { get; set; }

		public long SlipTs { get; set; }

		public float Rpm { get; set; }

		public float WheelLastAngularVelocity { get; set; }

		public float WheelRollAccumulator { get; set; }
	}
}
